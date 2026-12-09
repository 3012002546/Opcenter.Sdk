namespace Opcenter.Sdk.OperationalData.Entitys.Types.ProductionHistory_OP.Contracts;

/// <summary>
/// Represents the ApplicationLogKeyType value used by Opcenter.
/// </summary>
public class ApplicationLogKeyType
{
    /// <summary>
    /// The Opcenter MessageId input field.
    /// </summary>
    public int MessageId { get; set; }

    /// <summary>
    /// The Opcenter Owner input field. Maximum length: 255.
    /// </summary>
    public string Owner { get; set; } = string.Empty;
}
