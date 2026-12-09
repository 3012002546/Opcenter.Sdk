using System.Reflection;

namespace Opcenter.Sdk;

/// <summary>
/// Provides the shared OData query entry point for published Opcenter entities and views.
/// </summary>
/// <typeparam name="TEntity">
/// The model whose class name matches the published OData entity set.
/// </typeparam>
public abstract class QueryableEntity<TEntity> : EntityBase where TEntity : EntityBase
{
    private static readonly OpcenterAppAttribute? App = typeof(TEntity).GetCustomAttribute<OpcenterAppAttribute>();

    /// <summary>
    /// Reads matching entities using a raw OData query string.
    /// </summary>
    /// <param name="query">
    /// Optional OData query options with any required URL encoding.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancels the HTTP requests and response reads.
    /// </param>
    public static List<TEntity> GetRemoteEntities(string? query = null, CancellationToken cancellationToken = default)
    {
        return Task.Run(() => GetRemoteEntitiesAsync(query, cancellationToken), cancellationToken).GetAwaiter().GetResult();
    }

    /// <summary>
    /// Reads matching entities using OData query options.
    /// </summary>
    /// <param name="options">
    /// OData query option names, with or without a leading dollar sign, and their unencoded values.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancels the HTTP requests and response reads.
    /// </param>
    public static List<TEntity> GetRemoteEntities(
        IReadOnlyDictionary<string, string> options,
        CancellationToken cancellationToken = default)
    {
        return GetRemoteEntities(ODataQueryOptions.Encode(options), cancellationToken);
    }

    /// <summary>
    /// Reads matching entities asynchronously using a raw OData query string.
    /// </summary>
    /// <param name="query">
    /// Optional OData query options with any required URL encoding.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancels the HTTP requests and response reads.
    /// </param>
    public static Task<List<TEntity>> GetRemoteEntitiesAsync(
        string? query = null,
        CancellationToken cancellationToken = default)
    {
        return OpcenterSdk.QueryEntitiesAsync<TEntity>(GetAppName(), typeof(TEntity).Name, query, cancellationToken);
    }

    /// <summary>
    /// Reads matching entities asynchronously using OData query options.
    /// </summary>
    /// <param name="options">
    /// OData query option names, with or without a leading dollar sign, and their unencoded values.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancels the HTTP requests and response reads.
    /// </param>
    public static Task<List<TEntity>> GetRemoteEntitiesAsync(
        IReadOnlyDictionary<string, string> options,
        CancellationToken cancellationToken = default)
    {
        return GetRemoteEntitiesAsync(ODataQueryOptions.Encode(options), cancellationToken);
    }

    /// <summary>
    /// Starts a typed OData entity query.
    /// </summary>
    public static ODataEntityQuery<TEntity> Queryable()
    {
        return new ODataEntityQuery<TEntity>();
    }

    internal static Task<OpcenterReadResult<TEntity>> QueryPageAsync(string query, CancellationToken cancellationToken)
    {
        return OpcenterSdk.QueryAsync<TEntity>(GetAppName(), typeof(TEntity).Name, query, cancellationToken);
    }

    private static string GetAppName()
    {
        return App?.Name ?? throw new InvalidOperationException(
            $"Specify {nameof(OpcenterAppAttribute)} on {typeof(TEntity).Name}.");
    }
}
