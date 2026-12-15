using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.EQU_MS.Entities;

/// <summary>
/// The common relationship between a EquipmentConfiguration and its extensions.
/// </summary>
public interface IEquipmentConfigurationFacet : IFacet
{
    /// <summary>
    /// The EquipmentConfiguration owning the facet.
    /// </summary>
    EquipmentConfiguration? EquipmentConfiguration { get; }

    /// <summary>
    /// The identifier of the owning EquipmentConfiguration.
    /// </summary>
    Guid? EquipmentConfiguration_Id { get; }
}

/// <summary>
/// Base type for facets attached to a EquipmentConfiguration.
/// </summary>
public class EquipmentConfigurationFacet : Facet<EquipmentConfiguration>, IEquipmentConfigurationFacet
{
    /// <inheritdoc />
    [JsonIgnore]
    public EquipmentConfiguration? EquipmentConfiguration => Parent;

    /// <inheritdoc />
    public Guid? EquipmentConfiguration_Id => ParentId;
}
