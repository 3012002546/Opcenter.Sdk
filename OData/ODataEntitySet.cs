using System.Linq.Expressions;
using System.Reflection;

namespace Opcenter.Sdk;

/// <summary>
/// A published App collection that materializes a shared entity type.
/// </summary>
public sealed class ODataEntitySet<TEntity> where TEntity : EntityBase
{
    internal ODataEntitySet(string app, string name)
    {
        App = app;
        Name = name;
    }

    /// <summary>
    /// The App that publishes this collection.
    /// </summary>
    public string App { get; }

    /// <summary>
    /// The OData EntitySet name in this App.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Starts a typed query bound to this App and EntitySet.
    /// </summary>
    public ODataEntityQuery<TEntity> Queryable() => new(this);

    /// <inheritdoc cref="QueryableEntity{TEntity}.GetRemoteEntitiesAsync(string, CancellationToken)" />
    public Task<List<TEntity>> GetRemoteEntitiesAsync(string? query = null, CancellationToken cancellationToken = default)
        => OpcenterSdk.QueryEntitiesAsync<TEntity>(App, Name, query, cancellationToken);

    /// <inheritdoc cref="QueryableEntity{TEntity}.GetRemoteEntitiesAsync(IReadOnlyDictionary{string, string}, CancellationToken)" />
    public Task<List<TEntity>> GetRemoteEntitiesAsync(IReadOnlyDictionary<string, string> options, CancellationToken cancellationToken = default)
        => GetRemoteEntitiesAsync(ODataQueryOptions.Encode(options), cancellationToken);

    /// <inheritdoc cref="QueryableEntity{TEntity}.GetRemoteEntities(string, CancellationToken)" />
    public List<TEntity> GetRemoteEntities(string? query = null, CancellationToken cancellationToken = default)
        => Task.Run(() => GetRemoteEntitiesAsync(query, cancellationToken), cancellationToken).GetAwaiter().GetResult();

    /// <inheritdoc cref="QueryableEntity{TEntity}.GetRemoteEntities(IReadOnlyDictionary{string, string}, CancellationToken)" />
    public List<TEntity> GetRemoteEntities(IReadOnlyDictionary<string, string> options, CancellationToken cancellationToken = default)
        => GetRemoteEntities(ODataQueryOptions.Encode(options), cancellationToken);

    internal void ValidateMembers(LambdaExpression selector)
    {
        new ProjectionValidator(this, selector.Parameters[0]).Visit(selector.Body);
    }

    private sealed class ProjectionValidator : ExpressionVisitor
    {
        private readonly ODataEntitySet<TEntity> _set;
        private readonly ParameterExpression _parameter;

        internal ProjectionValidator(ODataEntitySet<TEntity> set, ParameterExpression parameter)
        {
            _set = set;
            _parameter = parameter;
        }

        protected override Expression VisitMember(MemberExpression node)
        {
            if (node.Member.GetCustomAttribute<PublishedInAttribute>() is { } projection
                && !projection.Supports(_set.App) && ODataFilter.GetPropertyPath(node, _parameter) is { } path)
            {
                throw new NotSupportedException($"{_set.App}/{_set.Name} does not publish '{path}'.");
            }
            return base.VisitMember(node);
        }
    }
}
