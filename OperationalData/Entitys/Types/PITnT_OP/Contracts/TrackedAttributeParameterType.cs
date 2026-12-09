using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.OperationalData.Entitys.Types.PITnT_OP.Contracts;

/// <summary>
/// Represents the TrackedAttributeParameterType value used by Opcenter.
/// </summary>
public class TrackedAttributeParameterType
{
    /// <summary>
    /// The Opcenter NId input field. Maximum length: 255.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter AttributeType input field.
    /// </summary>
    public SupportedTypes AttributeType { get; set; }

    /// <summary>
    /// The Opcenter AttributeValue input field. Maximum length: 255.
    /// </summary>
    public string? AttributeValue { get; set; }

    /// <summary>
    /// The Opcenter Operational input field.
    /// </summary>
    public bool? Operational { get; set; }
}
