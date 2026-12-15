using System.Globalization;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace Opcenter.Sdk;

/// <summary>
/// Builds and executes a typed OData collection query for an Opcenter entity.
/// </summary>
/// <typeparam name="TEntity">
/// The entity returned by the query.
/// </typeparam>
public sealed class ODataEntityQuery<TEntity> where TEntity : EntityBase
{
    private readonly Options _options;

    private ODataEntitySet<TEntity> EntitySet => _options.EntitySet ?? QueryableEntity<TEntity>.DefaultSet;

    internal ODataEntityQuery(ODataEntitySet<TEntity>? entitySet = null) : this(new Options(entitySet))
    {
    }

    private ODataEntityQuery(Options options)
    {
        _options = options;
    }

    /// <summary>
    /// Returns a query with the supplied OData predicate added to its filter.
    /// </summary>
    /// <param name="predicate">
    /// A condition to translate and execute on the OData service.
    /// </param>
    public ODataEntityQuery<TEntity> Where(Expression<Func<TEntity, bool>> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        if (predicate.Body is ConstantExpression { Value: true })
        {
            return this;
        }

        _options.EntitySet?.ValidateMembers(predicate);
        var condition = ODataFilter.Translate(predicate.Body, predicate.Parameters[0]);
        var filter = _options.Filter is null ? condition : $"({_options.Filter}) and ({condition})";
        return new ODataEntityQuery<TEntity>(_options with { Filter = filter });
    }

    /// <summary>
    /// Adds the predicate to the filter only when the condition is true.
    /// </summary>
    /// <param name="condition">
    /// Whether to add the filter to the query.
    /// </param>
    /// <param name="predicate">
    /// The condition to translate when the filter is enabled.
    /// </param>
    public ODataEntityQuery<TEntity> WhereIF(bool condition, Expression<Func<TEntity, bool>> predicate)
    {
        return condition ? Where(predicate) : this;
    }

    /// <summary>
    /// Orders results by an entity property in ascending order.
    /// </summary>
    /// <typeparam name="TKey">
    /// The type of the sort key.
    /// </typeparam>
    /// <param name="selector">
    /// The scalar entity property used as the sort key.
    /// </param>
    public ODataEntityQuery<TEntity> OrderBy<TKey>(Expression<Func<TEntity, TKey>> selector)
    {
        return SetOrder(selector, descending: false, thenBy: false);
    }

    /// <summary>
    /// Orders results by an entity property in descending order.
    /// </summary>
    /// <typeparam name="TKey">
    /// The type of the sort key.
    /// </typeparam>
    /// <param name="selector">
    /// The scalar entity property used as the sort key.
    /// </param>
    public ODataEntityQuery<TEntity> OrderByDescending<TKey>(Expression<Func<TEntity, TKey>> selector)
    {
        return SetOrder(selector, descending: true, thenBy: false);
    }

    /// <summary>
    /// Adds an ascending property to the existing ordering.
    /// </summary>
    /// <typeparam name="TKey">
    /// The type of the sort key.
    /// </typeparam>
    /// <param name="selector">
    /// The scalar entity property used as the sort key.
    /// </param>
    public ODataEntityQuery<TEntity> ThenBy<TKey>(Expression<Func<TEntity, TKey>> selector)
    {
        return SetOrder(selector, descending: false, thenBy: true);
    }

    /// <summary>
    /// Adds a descending property to the existing ordering.
    /// </summary>
    /// <typeparam name="TKey">
    /// The type of the sort key.
    /// </typeparam>
    /// <param name="selector">
    /// The scalar entity property used as the sort key.
    /// </param>
    public ODataEntityQuery<TEntity> ThenByDescending<TKey>(Expression<Func<TEntity, TKey>> selector)
    {
        return SetOrder(selector, descending: true, thenBy: true);
    }

    /// <summary>
    /// Skips the given number of results on the server.
    /// </summary>
    /// <param name="count">
    /// The number of results to skip.
    /// </param>
    public ODataEntityQuery<TEntity> Skip(int count)
    {
        if (count < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(count));
        }

        var top = _options.Top is int limit ? Math.Max(limit - count, 0) : (int?)null;
        return new ODataEntityQuery<TEntity>(_options with { Skip = checked(_options.Skip + count), Top = top });
    }

    /// <summary>
    /// Limits the number of results requested from the server.
    /// </summary>
    /// <param name="count">
    /// The maximum number of results to request.
    /// </param>
    public ODataEntityQuery<TEntity> Take(int count)
    {
        if (count < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(count));
        }

        return new ODataEntityQuery<TEntity>(_options with { Top = Math.Min(_options.Top ?? count, count) });
    }

    /// <summary>
    /// Selects the properties to request while retaining the original entity type.
    /// </summary>
    /// <param name="selectors">
    /// The entity properties to include in the response.
    /// </param>
    public ODataEntityQuery<TEntity> Select(params Expression<Func<TEntity, object?>>[] selectors)
    {
        ArgumentNullException.ThrowIfNull(selectors);

        var paths = selectors.SelectMany(selector =>
        {
            ArgumentNullException.ThrowIfNull(selector);
            _options.EntitySet?.ValidateMembers(selector);
            return selector.Body is NewExpression { Members: not null } projection
                ? projection.Arguments.Select(argument => GetPath(argument, selector.Parameters[0]))
                : new[] { GetPath(selector.Body, selector.Parameters[0]) };
        });

        return new ODataEntityQuery<TEntity>(_options with { Select = CombinePaths(_options.Select, paths) });
    }

    /// <summary>
    /// Requests the selected navigation properties along with the entity.
    /// </summary>
    /// <param name="selectors">
    /// The navigation properties to expand in the response.
    /// </param>
    public ODataEntityQuery<TEntity> Includes(params Expression<Func<TEntity, object?>>[] selectors)
    {
        ArgumentNullException.ThrowIfNull(selectors);

        var paths = selectors.Select(selector =>
        {
            ArgumentNullException.ThrowIfNull(selector);
            _options.EntitySet?.ValidateMembers(selector);
            var expression = UnwrapBoxing(selector.Body);
            if (!typeof(EntityBase).IsAssignableFrom(expression.Type)
                && !typeof(IEnumerable<EntityBase>).IsAssignableFrom(expression.Type))
            {
                throw new NotSupportedException($"'{selector}' does not select a navigation property.");
            }

            return GetPath(expression, selector.Parameters[0]);
        });

        return new ODataEntityQuery<TEntity>(_options with { Expand = CombinePaths(_options.Expand, paths) });
    }

    /// <summary>
    /// Requests the server's count of matching entities with the page response.
    /// </summary>
    public ODataEntityQuery<TEntity> IncludeCount()
    {
        return new ODataEntityQuery<TEntity>(_options with { Count = true });
    }

    /// <summary>
    /// Returns the URL-encoded OData query options without the host or entity path.
    /// </summary>
    public string ToUrl()
    {
        var options = new Dictionary<string, string>();
        if (_options.Filter is not null)
        {
            options.Add("filter", _options.Filter);
        }

        if (_options.OrderBy is not null)
        {
            options.Add("orderby", _options.OrderBy);
        }

        if (_options.Skip != 0)
        {
            options.Add("skip", _options.Skip.ToString(CultureInfo.InvariantCulture));
        }

        if (_options.Top is int top)
        {
            options.Add("top", top.ToString(CultureInfo.InvariantCulture));
        }

        if (_options.Select is not null)
        {
            options.Add("select", _options.Select);
        }

        if (_options.Expand is not null)
        {
            options.Add("expand", _options.Expand);
        }

        if (_options.Count)
        {
            options.Add("count", "true");
        }

        return ODataQueryOptions.Encode(options);
    }

    /// <summary>
    /// Returns the encoded query options or the absolute OData request URL.
    /// </summary>
    /// <param name="absolute">
    /// True to include the configured Opcenter address and entity set path.
    /// </param>
    public string ToUrl(bool absolute)
    {
        var query = ToUrl();
        if (!absolute)
        {
            return query;
        }

        var entitySet = EntitySet;
        return OpcenterSdk.GetQueryAddress(entitySet.App, entitySet.Name, query).AbsoluteUri;
    }

    /// <summary>
    /// Reads all pages of matching entities from Opcenter.
    /// </summary>
    /// <param name="cancellationToken">
    /// Cancels the HTTP requests and response reads.
    /// </param>
    public List<TEntity> ToList(CancellationToken cancellationToken = default)
    {
        return Task.Run(() => ToListAsync(cancellationToken), cancellationToken).GetAwaiter().GetResult();
    }

    /// <summary>
    /// Reads all pages of matching entities from Opcenter asynchronously.
    /// </summary>
    /// <param name="cancellationToken">
    /// Cancels the HTTP requests and response reads.
    /// </param>
    public async Task<List<TEntity>> ToListAsync(CancellationToken cancellationToken = default)
    {
        var result = await ReadCollectionAsync(cancellationToken).ConfigureAwait(false);
        return result.Value!;
    }

    /// <summary>
    /// Selects entity fields on the server and projects them into a scalar, DTO or anonymous type locally.
    /// </summary>
    public async Task<List<TResult>> ToListAsync<TResult>(Expression<Func<TEntity, TResult>> selector,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(selector);
        EntitySet.ValidateMembers(selector);
        IEnumerable<Expression> fields = selector.Body switch
        {
            NewExpression creation => creation.Arguments,
            MemberInitExpression init when init.Bindings.All(b => b is MemberAssignment) =>
                init.NewExpression.Arguments.Concat(init.Bindings.Cast<MemberAssignment>().Select(b => b.Expression)),
            _ => new[] { selector.Body }
        };
        var paths = fields.Select(field => GetPath(field, selector.Parameters[0])).ToArray();
        if (paths.Length == 0)
        {
            throw new NotSupportedException("Select at least one entity property.");
        }

        var query = new ODataEntityQuery<TEntity>(_options with { Select = CombinePaths(_options.Select, paths) });
        var project = selector.Compile();
        var results = new List<TResult>();
        await foreach (var entity in query.AsAsyncEnumerable(cancellationToken).ConfigureAwait(false))
        {
            results.Add(project(entity));
        }
        return results;
    }

    /// <summary>
    /// Reads one server page at a time. Stopping enumeration prevents further HTTP requests.
    /// </summary>
    public async IAsyncEnumerable<TEntity> AsAsyncEnumerable(
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var pages = OpcenterSdk.GetClient().ReadPagesAsync<TEntity>(
            EntitySet.App, EntitySet.Name, ToUrl(), _options.Top, cancellationToken);
        await foreach (var page in pages.ConfigureAwait(false))
        {
            foreach (var entity in page.Value!)
            {
                cancellationToken.ThrowIfCancellationRequested();
                yield return entity;
            }
        }
    }

    /// <summary>
    /// Checks for a matching row by requesting only the first identifier.
    /// </summary>
    public async Task<bool> AnyAsync(CancellationToken cancellationToken = default)
    {
        var query = new ODataEntityQuery<TEntity>(_options with { Select = nameof(EntityBase.Id), Expand = null, Count = false });
        return await query.FirstOrDefaultAsync(cancellationToken).ConfigureAwait(false) is not null;
    }

    /// <summary>
    /// Counts matching rows, applying Skip and Take to the server's unpaged count.
    /// </summary>
    public async Task<long> CountAsync(CancellationToken cancellationToken = default)
    {
        var query = new ODataEntityQuery<TEntity>(new Options(EntitySet, Filter: _options.Filter, Top: 0, Count: true));
        var page = await query.ToPageAsync(cancellationToken).ConfigureAwait(false);
        if (!page.Succeeded || page.Count is not long count || count < 0)
        {
            throw new JsonException(page.Error?.Message ?? "Opcenter did not return a valid @odata.count.");
        }

        var remaining = Math.Max(0, count - _options.Skip);
        return _options.Top is int limit ? Math.Min(remaining, limit) : remaining;
    }

    /// <summary>
    /// Reads a one-based page and requests the unpaged count. Use a stable sort order for consistent paging.
    /// </summary>
    public Task<OpcenterReadResult<TEntity>> ToPageListAsync(int pageIndex, int pageSize,
        CancellationToken cancellationToken = default)
    {
        if (pageIndex < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(pageIndex));
        }
        if (pageSize < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(pageSize));
        }

        return Skip(checked((pageIndex - 1) * pageSize)).Take(pageSize).IncludeCount()
            .ReadCollectionAsync(cancellationToken);
    }

    private Task<OpcenterReadResult<TEntity>> ReadCollectionAsync(CancellationToken cancellationToken)
    {
        return OpcenterSdk.GetClient().ReadCollectionAsync<TEntity>(
            EntitySet.App, EntitySet.Name, ToUrl(), _options.Top, cancellationToken);
    }

    /// <summary>
    /// Reads the first page, including the count and continuation link when the server returns them.
    /// </summary>
    /// <param name="cancellationToken">
    /// Cancels the HTTP requests and response reads.
    /// </param>
    public OpcenterReadResult<TEntity> ToPage(CancellationToken cancellationToken = default)
    {
        return Task.Run(() => ToPageAsync(cancellationToken), cancellationToken).GetAwaiter().GetResult();
    }

    /// <summary>
    /// Reads the first page asynchronously, including the count and continuation link when available.
    /// </summary>
    /// <param name="cancellationToken">
    /// Cancels the HTTP requests and response reads.
    /// </param>
    public Task<OpcenterReadResult<TEntity>> ToPageAsync(CancellationToken cancellationToken = default)
    {
        return OpcenterSdk.QueryAsync<TEntity>(EntitySet.App, EntitySet.Name, ToUrl(), cancellationToken);
    }

    /// <summary>
    /// Reads the first matching entity, or returns null for an empty result.
    /// </summary>
    /// <param name="cancellationToken">
    /// Cancels the HTTP requests and response reads.
    /// </param>
    public TEntity? FirstOrDefault(CancellationToken cancellationToken = default)
    {
        return Take(1).ToList(cancellationToken).FirstOrDefault();
    }

    /// <summary>
    /// Reads the first matching entity asynchronously, or returns null for an empty result.
    /// </summary>
    /// <param name="cancellationToken">
    /// Cancels the HTTP requests and response reads.
    /// </param>
    public async Task<TEntity?> FirstOrDefaultAsync(CancellationToken cancellationToken = default)
    {
        var results = await Take(1).ToListAsync(cancellationToken).ConfigureAwait(false);
        return results.FirstOrDefault();
    }

    private ODataEntityQuery<TEntity> SetOrder<TKey>(Expression<Func<TEntity, TKey>> selector, bool descending, bool thenBy)
    {
        ArgumentNullException.ThrowIfNull(selector);

        if (thenBy && _options.OrderBy is null)
        {
            throw new InvalidOperationException("Use OrderBy or OrderByDescending before adding a sort key.");
        }

        _options.EntitySet?.ValidateMembers(selector);
        var expression = UnwrapBoxing(selector.Body);
        if (typeof(EntityBase).IsAssignableFrom(expression.Type) || expression.Type != typeof(string)
            && typeof(System.Collections.IEnumerable).IsAssignableFrom(expression.Type))
        {
            throw new NotSupportedException($"'{selector}' does not select a sortable scalar property.");
        }

        var path = ODataFilter.GetSortKey(expression, selector.Parameters[0]);
        var order = descending ? $"{path} desc" : path;
        return new ODataEntityQuery<TEntity>(_options with { OrderBy = thenBy ? $"{_options.OrderBy},{order}" : order });
    }

    private static Expression UnwrapBoxing(Expression expression)
    {
        return expression is UnaryExpression { NodeType: ExpressionType.Convert, Type: var type } conversion
            && type == typeof(object) ? conversion.Operand : expression;
    }

    private static string GetPath(Expression expression, ParameterExpression entity)
    {
        if (UnwrapBoxing(expression) is MemberExpression member && ODataFilter.GetPropertyPath(member, entity) is { } path)
        {
            return path;
        }

        throw new NotSupportedException($"'{expression}' does not select an entity property.");
    }

    private static string? CombinePaths(string? existing, IEnumerable<string> paths)
    {
        var existingPaths = existing?.Split(',') ?? Array.Empty<string>();
        var combined = string.Join(",", existingPaths.Concat(paths).Distinct(StringComparer.Ordinal));
        return combined.Length == 0 ? null : combined;
    }

    private sealed record Options(
        ODataEntitySet<TEntity>? EntitySet,
        string? Filter = null,
        string? OrderBy = null,
        int Skip = 0,
        int? Top = null,
        string? Select = null,
        string? Expand = null,
        bool Count = false);
}
