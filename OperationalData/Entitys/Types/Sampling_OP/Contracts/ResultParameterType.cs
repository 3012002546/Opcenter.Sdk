using Opcenter.Sdk.OperationalData.Entitys.Types.Foundation;

namespace Opcenter.Sdk.OperationalData.Entitys.Types.Sampling_OP.Contracts;

/// <summary>
/// Represents the ResultParameterType value used by Opcenter.
/// </summary>
public class ResultParameterType
{
    /// <summary>
    /// The Opcenter Name input field. Maximum length: 255.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The Opcenter Description input field. Maximum length: 255.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The Opcenter ActualValue input field. Maximum length: 255.
    /// </summary>
    public string? ActualValue { get; set; }

    /// <summary>
    /// The Opcenter UoM input field. Maximum length: 255.
    /// </summary>
    public string? UoM { get; set; }

    /// <summary>
    /// The Opcenter AnalysisResult input field. Maximum length: 255.
    /// </summary>
    public string? AnalysisResult { get; set; }

    /// <summary>
    /// The Opcenter Comment input field. Maximum length: 255.
    /// </summary>
    public string? Comment { get; set; }

    /// <summary>
    /// The Opcenter LowerLimit input field. Maximum length: 255.
    /// </summary>
    public string? LowerLimit { get; set; }

    /// <summary>
    /// The Opcenter UpperLimit input field. Maximum length: 255.
    /// </summary>
    public string? UpperLimit { get; set; }

    /// <summary>
    /// The Opcenter LowSpec input field. Maximum length: 255.
    /// </summary>
    public string? LowSpec { get; set; }

    /// <summary>
    /// The Opcenter HighSpec input field. Maximum length: 255.
    /// </summary>
    public string? HighSpec { get; set; }

    /// <summary>
    /// The Opcenter DataType input field.
    /// </summary>
    public PrimitiveTypes? DataType { get; set; }

    /// <summary>
    /// The Opcenter LowDeviation input field. Maximum length: 255.
    /// </summary>
    public string? LowDeviation { get; set; }

    /// <summary>
    /// The Opcenter HighDeviation input field. Maximum length: 255.
    /// </summary>
    public string? HighDeviation { get; set; }

    /// <summary>
    /// The Opcenter Reanalysis input field. Maximum length: 255.
    /// </summary>
    public string? Reanalysis { get; set; }

    /// <summary>
    /// The Opcenter ReanalysisAllowed input field. Maximum length: 255.
    /// </summary>
    public string? ReanalysisAllowed { get; set; }

    /// <summary>
    /// The Opcenter ParameterId input field. Maximum length: 255.
    /// </summary>
    public string? ParameterId { get; set; }

    /// <summary>
    /// The Opcenter ParameterNode input field. Maximum length: 255.
    /// </summary>
    public string? ParameterNode { get; set; }

    /// <summary>
    /// The Opcenter ParameterGroupId input field. Maximum length: 255.
    /// </summary>
    public string? ParameterGroupId { get; set; }

    /// <summary>
    /// The Opcenter ParameterVersion input field. Maximum length: 255.
    /// </summary>
    public string? ParameterVersion { get; set; }
}
