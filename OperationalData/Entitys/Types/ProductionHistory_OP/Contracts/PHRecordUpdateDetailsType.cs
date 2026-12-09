using Opcenter.Sdk.OperationalData.Entitys.Types.Foundation;

namespace Opcenter.Sdk.OperationalData.Entitys.Types.ProductionHistory_OP.Contracts;

/// <summary>
/// Represents the PHRecordUpdateDetailsType value used by Opcenter.
/// </summary>
public class PHRecordUpdateDetailsType
{
    /// <summary>
    /// The Opcenter FieldNId input field. Maximum length: 255.
    /// </summary>
    public string FieldNId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter FieldType input field.
    /// </summary>
    public PrimitiveTypes FieldType { get; set; }

    /// <summary>
    /// The Opcenter FieldOldValue input field.
    /// </summary>
    public string? FieldOldValue { get; set; }

    /// <summary>
    /// The Opcenter FieldNewValue input field.
    /// </summary>
    public string? FieldNewValue { get; set; }

    /// <summary>
    /// The Opcenter EntityName input field. Maximum length: 255.
    /// </summary>
    public string EntityName { get; set; } = string.Empty;
}
