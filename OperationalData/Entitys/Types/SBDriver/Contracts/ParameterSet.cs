namespace Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

/// <summary>
/// Represents the ParameterSet value used by Opcenter.
/// </summary>
public class ParameterSet
{
    /// <summary>
    /// The Opcenter ParameterId input field. Maximum length: 255.
    /// </summary>
    public string? ParameterId { get; set; }

    /// <summary>
    /// The Opcenter ParameterName input field. Maximum length: 255.
    /// </summary>
    public string? ParameterName { get; set; }

    /// <summary>
    /// The Opcenter ParameterDataTypeId input field. Maximum length: 255.
    /// </summary>
    public string? ParameterDataTypeId { get; set; }

    /// <summary>
    /// The Opcenter ContID input field. Maximum length: 255.
    /// </summary>
    public string ContID { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter TermID input field. Maximum length: 255.
    /// </summary>
    public string TermID { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter ParameterValue input field.
    /// </summary>
    public string? ParameterValue { get; set; }

    /// <summary>
    /// The Opcenter ParameterValueId input field. Maximum length: 255.
    /// </summary>
    public string? ParameterValueId { get; set; }

    /// <summary>
    /// The Opcenter MaterialCode input field. Maximum length: 255.
    /// </summary>
    public string? MaterialCode { get; set; }

    /// <summary>
    /// The Opcenter MaterialName input field. Maximum length: 255.
    /// </summary>
    public string? MaterialName { get; set; }

    /// <summary>
    /// The Opcenter ParameterUsageType input field. Maximum length: 255.
    /// </summary>
    public string ParameterUsageType { get; set; } = string.Empty;
}
