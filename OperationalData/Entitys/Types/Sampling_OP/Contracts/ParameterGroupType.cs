namespace Opcenter.Sdk.OperationalData.Entitys.Types.Sampling_OP.Contracts;

/// <summary>
/// Represents the ParameterGroupType value used by Opcenter.
/// </summary>
public class ParameterGroupType
{
    /// <summary>
    /// The Opcenter ParameterGroupId input field. Maximum length: 255.
    /// </summary>
    public string? ParameterGroupId { get; set; }

    /// <summary>
    /// The Opcenter ParameterGroupNode input field. Maximum length: 255.
    /// </summary>
    public string? ParameterGroupNode { get; set; }

    /// <summary>
    /// The Opcenter Name input field. Maximum length: 255.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The Opcenter Description input field. Maximum length: 255.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The Opcenter Comments input field. Maximum length: 255.
    /// </summary>
    public string? Comments { get; set; }

    /// <summary>
    /// The Opcenter Reanalysis input field. Maximum length: 255.
    /// </summary>
    public string? Reanalysis { get; set; }

    /// <summary>
    /// The Opcenter ReanalysisAllowed input field. Maximum length: 255.
    /// </summary>
    public string? ReanalysisAllowed { get; set; }

    /// <summary>
    /// The Opcenter ResultParameterType input field.
    /// </summary>
    public List<ResultParameterType>? ResultParameterType { get; set; }

    /// <summary>
    /// The Opcenter AnalysisResult input field. Maximum length: 255.
    /// </summary>
    public string AnalysisResult { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter ParameterGroupVersion input field. Maximum length: 255.
    /// </summary>
    public string? ParameterGroupVersion { get; set; }
}
