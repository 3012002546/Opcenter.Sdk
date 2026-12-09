namespace Opcenter.Sdk.OperationalData.Entitys.Types.PICore.Contracts;

/// <summary>
/// Use this Parameter Type to define an MTU of an Actual Material of a Work Order Operation.
/// </summary>
public class WorkOrderOperationActualMaterialMTU
{
    /// <summary>
    /// The natural identifier of the Material Lot. Maximum length: 255
    /// </summary>
    public string? MaterialLotNId { get; set; }

    /// <summary>
    /// The natural identifier of the MTU. Maximum length: 255
    /// </summary>
    public string? MTUNId { get; set; }

    /// <summary>
    /// The natural identifier of the UoM used to express the quantity of Material. Maximum length: 255
    /// </summary>
    public string? UoMNId { get; set; }

    /// <summary>
    /// The planned quantity of Material of the MTU or of the Material Lot.
    /// </summary>
    public decimal? QuantityRequired { get; set; }

    /// <summary>
    /// The quantity of Material of the MTU or of the Material Lot.
    /// </summary>
    public decimal? QuantityActual { get; set; }

    /// <summary>
    /// Eqiupment assigned to the MTU ot Material Lot. Maximum length: 255
    /// </summary>
    public string? EquipmentNId { get; set; }

    /// <summary>
    /// The Potency of the Material Lot.
    /// </summary>
    public decimal? LotPotency { get; set; }

    /// <summary>
    /// The Density of the Material Lot.
    /// </summary>
    public decimal? LotDensity { get; set; }

    /// <summary>
    /// Natural Identifier of the Material Tracking Unit Aggregate to which the MTU is associated. Maximum
    /// length: 255
    /// </summary>
    public string? MTUAggregateNId { get; set; }
}
