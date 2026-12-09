namespace Opcenter.Sdk.OperationalData.Entitys.Types.Sampling_OP.Contracts;

/// <summary>
/// Represents the InfoFieldParameterType value used by Opcenter.
/// </summary>
public class InfoFieldParameterType
{
    /// <summary>
    /// The Opcenter NId input field. Maximum length: 255.
    /// </summary>
    public string? NId { get; set; }

    /// <summary>
    /// The Opcenter Name input field. Maximum length: 255.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The Opcenter InfoFieldId input field. Maximum length: 255.
    /// </summary>
    public string? InfoFieldId { get; set; }

    /// <summary>
    /// The Opcenter InfoFieldNode input field. Maximum length: 255.
    /// </summary>
    public string? InfoFieldNode { get; set; }

    /// <summary>
    /// The Opcenter InfoFieldValue input field.
    /// </summary>
    public string? InfoFieldValue { get; set; }

    /// <summary>
    /// The Opcenter InfoFieldVersion input field. Maximum length: 255.
    /// </summary>
    public string? InfoFieldVersion { get; set; }

    /// <summary>
    /// The Opcenter DisplayType input field. Maximum length: 255.
    /// </summary>
    public string? DisplayType { get; set; }

    /// <summary>
    /// The Opcenter RadioButtonGroup input field. Maximum length: 255.
    /// </summary>
    public string? RadioButtonGroup { get; set; }
}
