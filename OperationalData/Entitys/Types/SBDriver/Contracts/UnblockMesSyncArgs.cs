namespace Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

/// <summary>
/// Represents the UnblockMesSyncArgs value used by Opcenter.
/// </summary>
public class UnblockMesSyncArgs
{
    /// <summary>
    /// The Opcenter BatchOrderCategory input field. Maximum length: 255.
    /// </summary>
    public string? BatchOrderCategory { get; set; }

    /// <summary>
    /// The Opcenter BatchOrder input field. Maximum length: 255.
    /// </summary>
    public string? BatchOrder { get; set; }

    /// <summary>
    /// The Opcenter BatchHandle input field. Maximum length: 255.
    /// </summary>
    public string? BatchHandle { get; set; }

    /// <summary>
    /// The Opcenter BatchName input field. Maximum length: 255.
    /// </summary>
    public string? BatchName { get; set; }

    /// <summary>
    /// The Opcenter ContID input field. Maximum length: 255.
    /// </summary>
    public string ContID { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter TermID input field. Maximum length: 255.
    /// </summary>
    public string TermID { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter ParameterId input field. Maximum length: 255.
    /// </summary>
    public string? ParameterId { get; set; }

    /// <summary>
    /// The Opcenter ParameterName input field. Maximum length: 255.
    /// </summary>
    public string ParameterName { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter ParameterDataTypeId input field. Maximum length: 255.
    /// </summary>
    public string? ParameterDataTypeId { get; set; }

    /// <summary>
    /// The Opcenter ParameterValue input field.
    /// </summary>
    public string? ParameterValue { get; set; }

    /// <summary>
    /// The Opcenter ParameterValueId input field. Maximum length: 255.
    /// </summary>
    public string? ParameterValueId { get; set; }
}
