namespace Opcenter.Sdk.OperationalData.Entitys.Types.TSK_OP.Reading;

/// <summary>
/// Represents the TaskFlowType_Siemens_SimaticIT_OperationalData_TSK_OP_OPModel_Types value used by Opcenter.
/// </summary>
public class TaskFlowType_Siemens_SimaticIT_OperationalData_TSK_OP_OPModel_Types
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
    /// The Opcenter IterationGroupId input field.
    /// </summary>
    public Guid? IterationGroupId { get; set; }

    /// <summary>
    /// The Opcenter ContinueOnSuccess input field.
    /// </summary>
    public bool? ContinueOnSuccess { get; set; }

    /// <summary>
    /// The Opcenter ContinueOnFailure input field.
    /// </summary>
    public bool? ContinueOnFailure { get; set; }

    /// <summary>
    /// The Opcenter TaskFlow input field.
    /// </summary>
    public string? TaskFlow { get; set; }
}
