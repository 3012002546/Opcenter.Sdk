namespace Opcenter.Sdk.OperationalData.Entitys.Types.BRC_OP.Contracts;

/// <summary>
/// Represents the ValidationCheckHistoryParameterType value used by Opcenter.
/// </summary>
public class ValidationCheckHistoryParameterType
{
    /// <summary>
    /// The Opcenter BarcodeRuleNId input field. Maximum length: 255.
    /// </summary>
    public string BarcodeRuleNId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter RuleExpression input field. Maximum length: 2500.
    /// </summary>
    public string RuleExpression { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter IsValid input field.
    /// </summary>
    public bool IsValid { get; set; }

    /// <summary>
    /// The Opcenter Timestamp input field.
    /// </summary>
    public DateTimeOffset Timestamp { get; set; }
}
