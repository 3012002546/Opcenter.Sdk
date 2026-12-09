namespace Opcenter.Sdk.OperationalData.Entitys.Types.PICore.Contracts;

/// <summary>
/// No description provided
/// </summary>
public class WorkOrderRequiredMaterialDetails
{
    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? MaterialNId { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string MaterialRevision { get; set; } = string.Empty;

    /// <summary>
    /// -
    /// </summary>
    public decimal? QuantityRequired { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public decimal? QuantityActual { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string UoM { get; set; } = string.Empty;

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? MaterialName { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public List<WorkOrderRequiredMaterialDetailsWoOp>? WoOpList { get; set; }
}
