using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.OperationalData.Entitys.Types.PITnT_OP.Contracts;

/// <summary>
/// Represents the TrackedPropertyWithAttributesParameterType value used by Opcenter.
/// </summary>
public class TrackedPropertyWithAttributesParameterType
{
    /// <summary>
    /// The Opcenter NId input field. Maximum length: 255.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter PropertyType input field.
    /// </summary>
    public SupportedTypes PropertyType { get; set; }

    /// <summary>
    /// The Opcenter PropertyValue input field. Maximum length: 255.
    /// </summary>
    public string? PropertyValue { get; set; }

    /// <summary>
    /// The Opcenter Operational input field.
    /// </summary>
    public bool? Operational { get; set; }

    /// <summary>
    /// The Opcenter Attributes input field.
    /// </summary>
    public List<TrackedAttributeParameterType>? Attributes { get; set; }
}
