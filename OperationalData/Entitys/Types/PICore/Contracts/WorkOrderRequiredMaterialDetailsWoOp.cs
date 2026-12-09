namespace Opcenter.Sdk.OperationalData.Entitys.Types.PICore.Contracts;

/// <summary>
/// No description provided
/// </summary>
public class WorkOrderRequiredMaterialDetailsWoOp
{
    /// <summary>
    /// -
    /// </summary>
    public WorkOrderOperationRequiredMaterialDetails? WOMatReqMTU { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string WorkOrderOperationNId { get; set; } = string.Empty;
}
