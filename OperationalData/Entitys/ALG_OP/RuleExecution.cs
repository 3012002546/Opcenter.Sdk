using Opcenter.Sdk.OperationalData.Entitys.Types.ALG_MS.Reading;
using Opcenter.Sdk.OperationalData.Entitys.Types.ALG_OP.Reading;

namespace Opcenter.Sdk.OperationalData.Entitys.ALG_OP;

/// <summary>
/// Defines a Rule Execution, to record the details rule execution.
/// </summary>
[OpcenterApp(OpcenterApps.ApplicationLog)]
public class RuleExecution : Entity<RuleExecution>
{
    /// <summary>
    /// The Natural Key Identifier of the Rule. Maximum length: 255
    /// </summary>
    public string? RuleNId { get; set; }

    /// <summary>
    /// Indicates the date and time of the previous execution of the Rule.
    /// </summary>
    public DateTimeOffset? LastRun { get; set; }

    /// <summary>
    /// Denotes the number of rows that are marked to be cleaned from the most recent rule execution.
    /// </summary>
    public int? RowsSelected { get; set; }

    /// <summary>
    /// Indicates the status of the previous rule execution. Is one of the following: 0 = Failure, 1 =
    /// Success.
    /// </summary>
    public ResultType? LastRunResult { get; set; }

    /// <summary>
    /// Indicates the scheduled date and time for the upcoming rule execution.
    /// </summary>
    public DateTimeOffset? NextRun { get; set; }

    /// <summary>
    /// The start time of the rule execution.
    /// </summary>
    public DateTimeOffset? StartTime { get; set; }

    /// <summary>
    /// The end time of the Rule execution.
    /// </summary>
    public DateTimeOffset? EndTime { get; set; }

    /// <summary>
    /// More details of the execution error. Maximum length: 1024
    /// </summary>
    public string? ErrorDescription { get; set; }

    /// <summary>
    /// Indicates the current status of rule execution. Is one of the following: 1 = Locked, 2 = InProgress, 3
    /// = Completed, 4 = Aborted, 5 = Enabled, 6 = Disabled.
    /// </summary>
    public ApplicationLogStatusType? Status { get; set; }

    /// <summary>
    /// Indicates the number of times a rule execution has timed out.
    /// </summary>
    public int? NoOfTimeOut { get; set; }

    /// <summary>
    /// Unique identifier of a rule execution.
    /// </summary>
    public Guid? ExecutionId { get; set; }
}
