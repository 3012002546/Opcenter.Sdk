using Opcenter.Sdk.Librarys.EQU_MS.Entities;

namespace Opcenter.Sdk.Librarys.PIEquipment_MS.Facets;

/// <summary>
/// The MaterialBehaviorConfiguration facet published by PIEquipment_MS for EquipmentConfiguration.
/// </summary>
public interface IMaterialBehaviorConfiguration : IEquipmentConfigurationFacet
{
    /// <summary>
    /// The natural key identifier of the Material Behavior Type to be applied. Maximum length: 255
    /// </summary>
    string? MaterialBehaviorTypeNId { get; }
}

/// <summary>
/// The PIEquipment_MS extension of EquipmentConfiguration.
/// </summary>
public sealed class MaterialBehaviorConfiguration : EquipmentConfigurationFacet, IMaterialBehaviorConfiguration
{
    /// <inheritdoc />
    public string? MaterialBehaviorTypeNId { get; set; }
}
