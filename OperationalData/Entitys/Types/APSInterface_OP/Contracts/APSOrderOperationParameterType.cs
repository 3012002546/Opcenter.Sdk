namespace Opcenter.Sdk.OperationalData.Entitys.Types.APSInterface_OP.Contracts;

/// <summary>
/// Represents the APSOrderOperationParameterType value used by Opcenter.
/// </summary>
public class APSOrderOperationParameterType
{
    /// <summary>
    /// The Opcenter NId input field. Maximum length: 255.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter EstimatedEndTime input field.
    /// </summary>
    public DateTimeOffset? EstimatedEndTime { get; set; }

    /// <summary>
    /// The Opcenter EstimatedStartTime input field.
    /// </summary>
    public DateTimeOffset? EstimatedStartTime { get; set; }

    /// <summary>
    /// The Opcenter AssignedResourceNId input field. Maximum length: 255.
    /// </summary>
    public string? AssignedResourceNId { get; set; }

    /// <summary>
    /// The Opcenter OrderNId input field. Maximum length: 255.
    /// </summary>
    public string OrderNId { get; set; } = string.Empty;
}
