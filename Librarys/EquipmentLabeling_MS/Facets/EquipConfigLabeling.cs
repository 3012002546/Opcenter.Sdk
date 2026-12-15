using Opcenter.Sdk.Librarys.EQU_MS.Entities;

namespace Opcenter.Sdk.Librarys.EquipmentLabeling_MS.Facets;

/// <summary>
/// The EquipConfigLabeling facet published by EquipmentLabeling_MS for EquipmentConfiguration.
/// </summary>
public interface IEquipConfigLabeling : IEquipmentConfigurationFacet
{
    /// <summary>
    /// The name of the printer that is associated with the Equipment Configuration. Maximum length: 255
    /// </summary>
    string? Printer { get; }

    /// <summary>
    /// The natural key identifier of the Label Template used for Equipment Lable Printing. Maximum length:
    /// 255
    /// </summary>
    string? DefaultLabelTemplate { get; }
}

/// <summary>
/// The EquipmentLabeling_MS extension of EquipmentConfiguration.
/// </summary>
public sealed class EquipConfigLabeling : EquipmentConfigurationFacet, IEquipConfigLabeling
{
    /// <inheritdoc />
    public string? Printer { get; set; }

    /// <inheritdoc />
    public string? DefaultLabelTemplate { get; set; }
}
