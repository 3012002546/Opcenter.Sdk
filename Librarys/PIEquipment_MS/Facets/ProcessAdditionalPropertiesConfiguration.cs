using Opcenter.Sdk.Librarys.EQU_MS.Entities;
using Opcenter.Sdk.Librarys.UDM_RF.Reading;

namespace Opcenter.Sdk.Librarys.PIEquipment_MS.Facets;

/// <summary>
/// The ProcessAdditionalPropertiesConfiguration facet published by PIEquipment_MS for
/// EquipmentConfiguration.
/// </summary>
public interface IProcessAdditionalPropertiesConfiguration : IEquipmentConfigurationFacet
{
    /// <summary>
    /// The minimum quantity that can be stored in the equipment.
    /// </summary>
    decimal? MinQuantity { get; }

    /// <summary>
    /// The maximum quantity that can be stored in the equipment.
    /// </summary>
    decimal? MaxQuantity { get; }

    /// <summary>
    /// The minimum level that can be stored in the equipment.
    /// </summary>
    decimal? MinLevel { get; }

    /// <summary>
    /// The maximum level that can be stored in the equipment.
    /// </summary>
    decimal? MaxLevel { get; }

    /// <summary>
    /// The quantity that is stored in the equipment.
    /// </summary>
    QuantityType? Quantity { get; }

    /// <summary>
    /// A flag that indicates if the piece of equipment should only handle a material issued from a single
    /// lot. Default: false
    /// </summary>
    bool? IsSingleLot { get; }

    /// <summary>
    /// A flag that indicates if the piece of equipment should only handle one kind of material. Default:
    /// false
    /// </summary>
    bool? IsSingleMaterial { get; }

    /// <summary>
    /// The Material Group allowed to be used with the piece of equipment. Maximum length: 255
    /// </summary>
    string? AllowedMaterialGroupNId { get; }

    /// <summary>
    /// The Material allowed to be used with the piece of equipment. Maximum length: 255
    /// </summary>
    string? AllowedMaterialNId { get; }

    /// <summary>
    /// The identifier of the state machine on which the system will rely on, in order to manage the main
    /// state of the piece of equipment (respective to this Equipment Configuration). Maximum length: 255
    /// </summary>
    string? MainStateMachineNId { get; }
}

/// <summary>
/// The PIEquipment_MS extension of EquipmentConfiguration.
/// </summary>
public sealed class ProcessAdditionalPropertiesConfiguration : EquipmentConfigurationFacet, IProcessAdditionalPropertiesConfiguration
{
    /// <inheritdoc />
    public decimal? MinQuantity { get; set; }

    /// <inheritdoc />
    public decimal? MaxQuantity { get; set; }

    /// <inheritdoc />
    public decimal? MinLevel { get; set; }

    /// <inheritdoc />
    public decimal? MaxLevel { get; set; }

    /// <inheritdoc />
    public QuantityType? Quantity { get; set; }

    /// <inheritdoc />
    public bool? IsSingleLot { get; set; }

    /// <inheritdoc />
    public bool? IsSingleMaterial { get; set; }

    /// <inheritdoc />
    public string? AllowedMaterialGroupNId { get; set; }

    /// <inheritdoc />
    public string? AllowedMaterialNId { get; set; }

    /// <inheritdoc />
    public string? MainStateMachineNId { get; set; }
}
