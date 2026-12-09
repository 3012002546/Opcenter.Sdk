namespace Opcenter.Sdk;

/// <summary>
/// Holds server-managed Opcenter entity fields. Setters allow SDK consumers to materialize the model.
/// </summary>
/// <remarks>
/// Opcenter generates the Guid primary key for a standard entity.
/// </remarks>
public abstract class Entity : EntityBase
{
    /// <summary>
    /// Identifies the natural key, to be set by the derived entity factory.
    /// </summary>
    public Guid AId { get; set; }

    /// <summary>
    /// Specifies the type of the entity.
    /// </summary>
    public string? EntityType { get; set; }

    /// <summary>
    /// Specifies the time of creation of the entity.
    /// </summary>
    public DateTimeOffset CreatedOn { get; set; }

    /// <summary>
    /// Specifies the time of the last update of the entity.
    /// </summary>
    public DateTimeOffset LastUpdatedOn { get; set; }

    /// <summary>
    /// Identifies the concurrency token, used for optimistic concurrency.
    /// </summary>
    public long? ConcurrencyToken { get; set; }

    /// <summary>
    /// Identifies the raw data version, used for optimistic concurrency.
    /// </summary>
    public long ConcurrencyVersion { get; set; }

    /// <summary>
    /// Identifies the optimistic version, used for optimistic concurrency.
    /// </summary>
    public byte[]? OptimisticVersion { get; set; }

    /// <summary>
    /// Indicates whether the entity is logically deleted. Used internally by Opcenter.
    /// </summary>
    public long IsDeleted { get; set; }

    /// <summary>
    /// Tells whether the entity is frozen.
    /// </summary>
    public bool IsFrozen { get; set; }

    /// <summary>
    /// Tells whether the entity is to be physically deleted from the database.
    /// </summary>
    public bool ToBeCleaned { get; set; }
}

/// <summary>
/// Adds typed query methods to a full Opcenter entity model.
/// </summary>
/// <typeparam name="TEntity">
/// The model whose class name matches the published OData entity set.
/// </typeparam>
public abstract class Entity<TEntity> : Entity where TEntity : Entity
{
    /// <inheritdoc cref="QueryableEntity{TEntity}.GetRemoteEntities(string, CancellationToken)" />
    public static List<TEntity> GetRemoteEntities(string? query = null, CancellationToken cancellationToken = default)
    {
        return QueryableEntity<TEntity>.GetRemoteEntities(query, cancellationToken);
    }

    /// <inheritdoc cref="QueryableEntity{TEntity}.GetRemoteEntities(IReadOnlyDictionary{string, string}, CancellationToken)" />
    public static List<TEntity> GetRemoteEntities(
        IReadOnlyDictionary<string, string> options,
        CancellationToken cancellationToken = default)
    {
        return QueryableEntity<TEntity>.GetRemoteEntities(options, cancellationToken);
    }

    /// <inheritdoc cref="QueryableEntity{TEntity}.GetRemoteEntitiesAsync(string, CancellationToken)" />
    public static Task<List<TEntity>> GetRemoteEntitiesAsync(
        string? query = null,
        CancellationToken cancellationToken = default)
    {
        return QueryableEntity<TEntity>.GetRemoteEntitiesAsync(query, cancellationToken);
    }

    /// <inheritdoc cref="QueryableEntity{TEntity}.GetRemoteEntitiesAsync(IReadOnlyDictionary{string, string}, CancellationToken)" />
    public static Task<List<TEntity>> GetRemoteEntitiesAsync(
        IReadOnlyDictionary<string, string> options,
        CancellationToken cancellationToken = default)
    {
        return QueryableEntity<TEntity>.GetRemoteEntitiesAsync(options, cancellationToken);
    }

    /// <inheritdoc cref="QueryableEntity{TEntity}.Queryable" />
    public static ODataEntityQuery<TEntity> Queryable()
    {
        return QueryableEntity<TEntity>.Queryable();
    }
}
