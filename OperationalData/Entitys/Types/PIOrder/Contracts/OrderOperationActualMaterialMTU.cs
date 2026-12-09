namespace Opcenter.Sdk.OperationalData.Entitys.Types.PIOrder.Contracts;

/// <summary>
/// Use this parameter type to define a Material Requirement Actual MTU.
/// </summary>
public class OrderOperationActualMaterialMTU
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
    /// The planned quantity of Material of the MTU, or of the Material Lot.
    /// </summary>
    public decimal? QuantityRequired { get; set; }

    /// <summary>
    /// The natural identifier of the unit of measure used to express the quantity of Material. Maximum
    /// length: 255
    /// </summary>
    public string? UoMNId { get; set; }

    /// <summary>
    /// The quantity of Material of the MTU, or of the Material Lot.
    /// </summary>
    public decimal? QuantityActual { get; set; }

    /// <summary>
    /// The natural identifier of the Eqiupment assigned to the MTU to material lot. Maximum length: 255
    /// </summary>
    public string? EquipmentNId { get; set; }

    /// <summary>
    /// The potency of the Material Lot.
    /// </summary>
    public decimal? LotPotency { get; set; }

    /// <summary>
    /// The density of the Material Lot.
    /// </summary>
    public decimal? LotDensity { get; set; }
}
