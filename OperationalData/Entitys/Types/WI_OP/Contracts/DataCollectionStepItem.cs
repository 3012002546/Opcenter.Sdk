namespace Opcenter.Sdk.OperationalData.Entitys.Types.WI_OP.Contracts;

/// <summary>
/// Represents the DataCollectionStepItem value used by Opcenter.
/// </summary>
public class DataCollectionStepItem
{
    /// <summary>
    /// The Opcenter NId input field. Maximum length: 255.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter ItemValue input field.
    /// </summary>
    public string? ItemValue { get; set; }
}
