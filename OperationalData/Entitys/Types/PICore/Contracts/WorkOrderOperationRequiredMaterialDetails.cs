namespace Opcenter.Sdk.OperationalData.Entitys.Types.PICore.Contracts;

/// <summary>
/// Use this Parameter Type to define a Material Requirement detail
/// </summary>
public class WorkOrderOperationRequiredMaterialDetails
{
    /// <summary>
    /// The Id of the required material Maximum length: 255
    /// </summary>
    public string? MaterialNId { get; set; }

    /// <summary>
    /// The name of the required material Maximum length: 255
    /// </summary>
    public string? MaterialName { get; set; }

    /// <summary>
    /// The Sequence nummber of the required material.
    /// </summary>
    public decimal? Sequence { get; set; }

    /// <summary>
    /// The planned quantity of Material of the MTU, or of the Material Lot.
    /// </summary>
    public decimal? QuantityRequired { get; set; }

    /// <summary>
    /// The quantity of Material of the MTU, or of the Material Lot.
    /// </summary>
    public decimal? QuantityActual { get; set; }

    /// <summary>
    /// The list of Actual MTUs assigened to Operation
    /// </summary>
    public List<WorkOrderOperationActualMaterialMTU>? LotsMTUs { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string UoM { get; set; } = string.Empty;

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? RequirementTag { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? EquipmentNId { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public decimal? Tolerance { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public decimal? CurrentQuantity { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public decimal? MaterialPotency { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public decimal? MaterialDensity { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? ActualTag { get; set; }

    /// <summary>
    /// The Direction of a Work Order Operation material requirement or actual material. Maximum length: 255
    /// </summary>
    public string? Direction { get; set; }

    /// <summary>
    /// The Usage of a Work Order Operation material requirement or actual material. Maximum length: 255
    /// </summary>
    public string? Usage { get; set; }

    /// <summary>
    /// The revision of the required material Maximum length: 255
    /// </summary>
    public string MaterialRevision { get; set; } = string.Empty;

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? WorkOrderOperationNId { get; set; }
}
