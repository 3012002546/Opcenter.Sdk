using Opcenter.Sdk.Librarys.EQU_OP.Entities;

namespace Opcenter.Sdk.Librarys.EquipmentLabeling_OP.Facets;

/// <summary>
/// The EquipLabeling facet published by EquipmentLabeling_OP for Equipment.
/// </summary>
public interface IEquipLabeling : IEquipmentFacet
{
    /// <summary>
    /// The name of the printer that will print Equipment Labels. Maximum length: 255
    /// </summary>
    string? Printer { get; }

    /// <summary>
    /// The natural key identifier of the Label Template used for Equipment Printing. Maximum length: 255
    /// </summary>
    string? DefaultLabelTemplate { get; }
}

/// <summary>
/// The EquipmentLabeling_OP extension of Equipment.
/// </summary>
public sealed class EquipLabeling : EquipmentFacet, IEquipLabeling
{
    /// <inheritdoc />
    public string? Printer { get; set; }

    /// <inheritdoc />
    public string? DefaultLabelTemplate { get; set; }
}
