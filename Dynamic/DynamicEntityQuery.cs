using System.Globalization;
using System.Linq.Expressions;
using System.Text.Json;

namespace Opcenter.Sdk;

/// <summary>
/// A dynamic query bound to one connection and published entity set.
/// </summary>
public sealed class DynamicEntityQuery<T>
{
    private readonly OpcenterODataClient _client;
    private readonly string _app;
    private readonly string _set;
    private readonly Func<OpcenterRecord, T> _project;
    private readonly List<string> _select = new();
    private readonly List<string> _expand = new();
    private readonly List<string> _filters = new();
    private readonly List<DynamicField> _fields = new();
    private DynamicField? _orderBy;
    private bool _descending;
    private int? _top;
    private int? _skip;

    internal DynamicEntityQuery(OpcenterODataClient client, string app, string set, Func<OpcenterRecord, T> project)
    {
        _client = client;
        _app = app;
        _set = set;
        _project = project;
    }

    /// <summary>
    /// Selects published structural properties.
    /// </summary>
    public DynamicEntityQuery<T> Select(params string[] fields)
    {
        if (fields == null || fields.Length == 0) throw new ArgumentException("Select at least one field.");
        _select.AddRange(fields);
        return this;
    }

    /// <summary>
    /// Projects constant-name Get calls into an anonymous object or scalar.
    /// </summary>
    public DynamicEntityQuery<TResult> Select<TResult>(Expression<Func<OpcenterRecord, TResult>> selector)
    {
        ArgumentNullException.ThrowIfNull(selector);
        var fields = new List<string>();
        void Visit(Expression node)
        {
            if (node is NewExpression creation)
            {
                foreach (var arg in creation.Arguments) Visit(arg);
            }
            else fields.Add(DynamicField.From(node, selector.Parameters[0]).Name);
        }

        Visit(selector.Body);
        var next = new DynamicEntityQuery<TResult>(_client, _app, _set, selector.Compile(preferInterpretation: true))
        {
            _top = _top, _skip = _skip, _orderBy = _orderBy, _descending = _descending
        };
        next._fields.AddRange(_fields);
        next._filters.AddRange(_filters);
        next._expand.AddRange(_expand);
        return next.Select(fields.ToArray());
    }

    /// <summary>
    /// Expands a published navigation.
    /// </summary>
    public DynamicEntityQuery<T> Includes(string navigation)
    {
        _expand.Add(navigation);
        return this;
    }

    /// <summary>
    /// Adds a server-side predicate over Get&lt;T&gt; calls with constant field names.
    /// </summary>
    public DynamicEntityQuery<T> Where(Expression<Func<OpcenterRecord, bool>> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        if (predicate.Body is ConstantExpression { Value: true }) return this;

        // A failed translation must not leave a partial filter on this query.
        var fields = new List<DynamicField>();
        var filter = ODataFilter.Translate(predicate.Body, predicate.Parameters[0], fields);
        _fields.AddRange(fields);
        _filters.Add(filter);
        return this;
    }

    /// <summary>
    /// Adds the predicate only when the condition is true.
    /// </summary>
    public DynamicEntityQuery<T> WhereIF(bool condition, Expression<Func<OpcenterRecord, bool>> predicate)
        => condition ? Where(predicate) : this;

    /// <summary>
    /// Orders by one published scalar field, replacing any previous ordering.
    /// </summary>
    public DynamicEntityQuery<T> OrderBy<TKey>(Expression<Func<OpcenterRecord, TKey>> selector)
        => SetOrder(selector, descending: false);

    /// <summary>
    /// Orders by one published scalar field in descending order.
    /// </summary>
    public DynamicEntityQuery<T> OrderByDescending<TKey>(Expression<Func<OpcenterRecord, TKey>> selector)
        => SetOrder(selector, descending: true);

    private DynamicEntityQuery<T> SetOrder<TKey>(Expression<Func<OpcenterRecord, TKey>> selector, bool descending)
    {
        ArgumentNullException.ThrowIfNull(selector);
        _orderBy = DynamicField.From(selector.Body, selector.Parameters[0]);
        _descending = descending;
        return this;
    }

    /// <summary>
    /// Adds an equality condition with an escaped OData literal.
    /// </summary>
    public DynamicEntityQuery<T> Where(string field, object? value)
    {
        _filters.Add($"{field} eq {ODataFilter.FormatLiteral(value)}");
        _fields.Add(new DynamicField(field, null));
        return this;
    }

    /// <summary>
    /// Adds a raw OData condition from trusted application code.
    /// </summary>
    public DynamicEntityQuery<T> Where(string filter)
    {
        if (string.IsNullOrWhiteSpace(filter)) throw new ArgumentException("Specify an OData filter.");
        _filters.Add(filter);
        return this;
    }

    /// <summary>
    /// Limits rows across all pages.
    /// </summary>
    public DynamicEntityQuery<T> Take(int count)
    {
        _top = count >= 0 ? count : throw new ArgumentOutOfRangeException(nameof(count));
        return this;
    }

    /// <summary>
    /// Skips rows on the server.
    /// </summary>
    public DynamicEntityQuery<T> Skip(int count)
    {
        _skip = count >= 0 ? count : throw new ArgumentOutOfRangeException(nameof(count));
        return this;
    }

    /// <summary>
    /// Follows validated same-collection continuation links.
    /// </summary>
    public Task<List<T>> ToListAsync(CancellationToken cancellationToken = default) => ReadAsync(_top, cancellationToken);

    /// <summary>
    /// Requests at most one record and returns default on an empty result.
    /// </summary>
    public async Task<T?> FirstOrDefaultAsync(CancellationToken cancellationToken = default)
        => (await ReadAsync(_top == 0 ? 0 : 1, cancellationToken).ConfigureAwait(false)).FirstOrDefault();

    private async Task<List<T>> ReadAsync(int? limit, CancellationToken token)
    {
        var contract = await _client.ResolveAsync(_app, _set, ContractKind.Entity, token).ConfigureAwait(false);
        var type = contract.Model!;
        foreach (var name in _select) new DynamicField(name, null).Validate(type, _app, _set);
        foreach (var field in _fields) field.Validate(type, _app, _set);
        _orderBy?.Validate(type, _app, _set);
        foreach (var name in _expand)
            if (!type.NavigationProperties.Any(p => p.Name == name))
                throw new ArgumentException($"Unknown navigation {_app}/{_set}/{name}.");

        var options = new Dictionary<string, string>();
        if (_select.Count != 0) options["select"] = string.Join(",", _select.Distinct());
        if (_expand.Count != 0) options["expand"] = string.Join(",", _expand.Distinct());
        if (_filters.Count != 0)
            options["filter"] = _filters.Count == 1 ? _filters[0] : string.Join(" and ", _filters.Select(s => $"({s})"));
        if (_orderBy is { } order) options["orderby"] = _descending ? $"{order.Name} desc" : order.Name;
        if (limit.HasValue) options["top"] = limit.Value.ToString(CultureInfo.InvariantCulture);
        if (_skip.HasValue) options["skip"] = _skip.Value.ToString(CultureInfo.InvariantCulture);

        var rows = new List<T>();
        if (limit == 0) return rows;
        await foreach (var page in _client.ReadPagesAsync<JsonElement>(_app, _set, ODataQueryOptions.Encode(options),
            limit, token).ConfigureAwait(false))
        {
            foreach (var row in page.Value!) rows.Add(_project(new OpcenterRecord(row)));
        }
        return rows;
    }
}

internal readonly record struct DynamicField(string Name, Type? ClrType)
{
    internal static DynamicField From(Expression expression, ParameterExpression record)
    {
        if (expression is MethodCallExpression call && call.Object == record &&
            call.Method.DeclaringType == typeof(OpcenterRecord) && call.Method.Name == nameof(OpcenterRecord.Get) &&
            call.Arguments[0] is ConstantExpression { Value: string name } && !string.IsNullOrWhiteSpace(name))
            return new DynamicField(name, call.Type);

        throw new NotSupportedException("Use Get<T> on the query record with a constant field name.");
    }

    internal void Validate(EntityMetadata entity, string app, string set)
    {
        var name = Name;
        var field = entity.Properties.FirstOrDefault(p => p.Name == name)
            ?? throw new ArgumentException($"Unknown field {app}/{set}/{name}.");
        if (ClrType == null) return;

        var type = Nullable.GetUnderlyingType(ClrType) ?? ClrType;
        if (field.Type != "Edm." + type.Name || !(type.IsPrimitive || type == typeof(string) ||
            type == typeof(decimal) || type == typeof(Guid) || type == typeof(DateTimeOffset)))
            throw new ArgumentException($"Cannot use Get<{type.Name}> for {app}/{set}/{name} ({field.Type}) in a filter or sort.");
    }
}
