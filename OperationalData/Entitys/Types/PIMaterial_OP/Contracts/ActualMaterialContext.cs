namespace Opcenter.Sdk.OperationalData.Entitys.Types.PIMaterial_OP.Contracts;

/// <summary>
/// Represents the ActualMaterialContext value used by Opcenter.
/// </summary>
public class ActualMaterialContext
{
    /// <summary>
    /// The Opcenter OrderNId input field. Maximum length: 255.
    /// </summary>
    public string? OrderNId { get; set; }

    /// <summary>
    /// The Opcenter WorkOrderNId input field. Maximum length: 255.
    /// </summary>
    public string? WorkOrderNId { get; set; }

    /// <summary>
    /// The Opcenter WorkOrderOperationNId input field. Maximum length: 255.
    /// </summary>
    public string? WorkOrderOperationNId { get; set; }

    /// <summary>
    /// The Opcenter ActualMaterialSequence input field.
    /// </summary>
    public int? ActualMaterialSequence { get; set; }
}
