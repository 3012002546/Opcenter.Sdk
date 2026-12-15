using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.EQU_OP.Entities;

/// <summary>
/// The common relationship between a Equipment and its extensions.
/// </summary>
public interface IEquipmentFacet : IFacet
{
    /// <summary>
    /// The Equipment owning the facet.
    /// </summary>
    Equipment? Equipment { get; }

    /// <summary>
    /// The identifier of the owning Equipment.
    /// </summary>
    Guid? Equipment_Id { get; }
}

/// <summary>
/// Base type for facets attached to a Equipment.
/// </summary>
public class EquipmentFacet : Facet<Equipment>, IEquipmentFacet
{
    /// <inheritdoc />
    [JsonIgnore]
    public Equipment? Equipment => Parent;

    /// <inheritdoc />
    public Guid? Equipment_Id => ParentId;
}
