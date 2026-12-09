namespace Opcenter.Sdk.OperationalData.Entitys.Types.WorkInstruction.Contracts;

/// <summary>
/// Set of parameters representing the status of a TimeBased Inspection.
/// </summary>
public class TimeBasedInspectionStatus
{
    /// <summary>
    /// Value of the time expiration calculated considering also the Frequency value.
    /// </summary>
    public DateTimeOffset? CurrentTimerExpiration { get; set; }

    /// <summary>
    /// The countdown timer which indicates that after this value the timer will expire.
    /// </summary>
    public int? MandatoryInspectionWarningValue { get; set; }

    /// <summary>
    /// Identifier of the TimeBased Inspection Execution Engine.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// The Unit of Measure for the Mandatory Inspection Warning. It can be minute, hour or day. Maximum
    /// length: 255
    /// </summary>
    public string? MandatoryInspectionWarningUoM { get; set; }
}
