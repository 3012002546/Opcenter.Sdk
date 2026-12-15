using System.ComponentModel;
using System.Text.Json.Serialization;

namespace Opcenter.Sdk;

/// <summary>
/// Identifies an extension of an Opcenter entity.
/// </summary>
public interface IFacet
{
    /// <summary>
    /// The identifier of the facet row.
    /// </summary>
    Guid Id { get; }

    /// <summary>
    /// The full OP data model name of the facet.
    /// </summary>
    string? EntityType { get; }

    /// <summary>
    /// The type discriminator stored in the shared facet table.
    /// </summary>
    string? Discriminator { get; }
}

/// <summary>
/// Holds common fields of a facet stored separately from its parent entity.
/// </summary>
public abstract class Facet : Entity, IFacet
{
    /// <inheritdoc />
    public string? Discriminator { get; set; }

    /// <summary>
    /// The identifier of the parent entity.
    /// </summary>
    public Guid? ParentId { get; set; }

    /// <summary>
    /// The deletion marker belonging to the parent foreign key.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? ParentIsDeleted { get; set; }

    /// <summary>
    /// Supplies the derived instance created by a materializer while the current row is available.
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    [JsonIgnore]
    [PublishedIn]
    public Facet? MaterializedFacet { private get; set; }

    internal TFacet Resolve<TFacet>() where TFacet : Facet
    {
        if (MaterializedFacet is not TFacet facet)
        {
            return (TFacet)this;
        }

        facet.Id = Id;
        facet.AId = AId;
        facet.EntityType = EntityType;
        facet.IsDeleted = IsDeleted;
        facet.CreatedOn = CreatedOn;
        facet.LastUpdatedOn = LastUpdatedOn;
        facet.IsFrozen = IsFrozen;
        facet.ToBeCleaned = ToBeCleaned;
        facet.ConcurrencyToken = ConcurrencyToken;
        facet.ConcurrencyVersion = ConcurrencyVersion;
        facet.OptimisticVersion = OptimisticVersion;
        facet.ParentId = ParentId;
        facet.ParentIsDeleted = ParentIsDeleted;
        return facet;
    }
}

/// <summary>
/// Associates a facet with the entity that owns it.
/// </summary>
public abstract class Facet<TRoot> : Facet where TRoot : Entity
{
    /// <summary>
    /// The entity from which the facet collection was loaded.
    /// </summary>
    [JsonIgnore]
    public TRoot? Parent { get; private set; }

    internal static List<TFacet>? Attach<TFacet>(TRoot parent, List<TFacet>? rows) where TFacet : Facet<TRoot>
    {
        if (rows is null)
        {
            return null;
        }

        var facets = new List<TFacet>(rows.Count);
        foreach (var row in rows)
        {
            if (row.IsDeleted != 0)
            {
                continue;
            }

            var facet = row.Resolve<TFacet>();
            facet.Parent = parent;
            facets.Add(facet);
        }
        return facets;
    }
}
