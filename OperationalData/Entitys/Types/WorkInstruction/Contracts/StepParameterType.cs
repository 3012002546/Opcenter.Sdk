namespace Opcenter.Sdk.OperationalData.Entitys.Types.WorkInstruction.Contracts;

/// <summary>
/// Parameter Type for Step Details
/// </summary>
public class StepParameterType
{
    /// <summary>
    /// The primary key identifier of the Step Parameter Type.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Natural key identifier of the Step Parameter Type. Maximum length: 255
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The title of the Step Parameter Type. Maximum length: 255
    /// </summary>
    public string? Title { get; set; }

    /// <summary>
    /// Flag indicating whether the Step Parameter Type has been completed (True) or not (False).
    /// </summary>
    public bool? IsCompleted { get; set; }

    /// <summary>
    /// Indicates the name of the user who completes the Step Parameter Type. Maximum length: 255
    /// </summary>
    public string? CompletedBy { get; set; }

    /// <summary>
    /// Indicates date and time when the Step Parameter type is acknowledged.
    /// </summary>
    public DateTimeOffset? AcknowledgeOn { get; set; }

    /// <summary>
    /// Indicates the type of the Step Parameter.
    /// </summary>
    public global::Opcenter.Sdk.OperationalData.Entitys.Types.WI_OP.Contracts.WorkInstructionStepType? Type { get; set; }

    /// <summary>
    /// Indicates the Sequence number when a new Step Parameter type is added.
    /// </summary>
    public int? Sequence { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public List<StepItemParameterType>? Items { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public int? InstanceNumber { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public bool? IsSignaturePending { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? Instructions { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public Guid? WorkInstructionSection_Id { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public ScenarioConfigurationParameterType? ScenarioConfiguration { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public Guid? ScenarioInstanceId { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public bool? AvoidAcknowledge { get; set; }
}
