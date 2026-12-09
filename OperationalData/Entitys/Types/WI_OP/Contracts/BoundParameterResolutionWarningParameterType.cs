namespace Opcenter.Sdk.OperationalData.Entitys.Types.WI_OP.Contracts;

/// <summary>
/// Represents the BoundParameterResolutionWarningParameterType value used by Opcenter.
/// </summary>
public class BoundParameterResolutionWarningParameterType
{
    /// <summary>
    /// The Opcenter StepNId input field. Maximum length: 255.
    /// </summary>
    public string StepNId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter WarningMessage input field. Maximum length: 512.
    /// </summary>
    public string WarningMessage { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter DataCollectionItemNId input field. Maximum length: 255.
    /// </summary>
    public string DataCollectionItemNId { get; set; } = string.Empty;
}
