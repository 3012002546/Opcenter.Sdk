namespace Opcenter.Sdk.OperationalData.Entitys.Types.TSK_OP.Contracts;

/// <summary>
/// Represents the TaskFlowParameterType value used by Opcenter.
/// </summary>
public class TaskFlowParameterType
{
    /// <summary>
    /// The Opcenter Sequence input field.
    /// </summary>
    public int? Sequence { get; set; }

    /// <summary>
    /// The Opcenter MaxIterations input field.
    /// </summary>
    public int? MaxIterations { get; set; }

    /// <summary>
    /// The Opcenter TaskFlow input field. Maximum length: 255.
    /// </summary>
    public string TaskFlow { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter ContinueOnSuccess input field.
    /// </summary>
    public bool? ContinueOnSuccess { get; set; }

    /// <summary>
    /// The Opcenter ContinueOnFailure input field.
    /// </summary>
    public bool? ContinueOnFailure { get; set; }
}
