namespace Opcenter.Sdk.OperationalData.Entitys.Types.ProductionHistory.Contracts;

/// <summary>
/// Defines the (key, value) of context stored in ContextFields entity.
/// </summary>
public class ContextFieldValueType
{
    /// <summary>
    /// The natural identifier of the context field. Maximum length: 255
    /// </summary>
    public string ContextFieldNId { get; set; } = string.Empty;

    /// <summary>
    /// The value of the context field. Maximum length: 512
    /// </summary>
    public string ContextFieldValue { get; set; } = string.Empty;
}
