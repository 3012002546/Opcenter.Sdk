using Opcenter.Sdk.MasterData.Entitys.Types.ALG_MS.Contracts;
using Opcenter.Sdk.MasterData.Entitys.Types.ALG_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.ReadingFunctions.ApplicationLog;

/// <summary>
/// Retrieves the details of Rule and RuleExecution information for the application log maintenance screen.
/// </summary>
[OpcenterApp(OpcenterApps.ApplicationLog)]
public sealed class GetRuleAndExecutionInformation
    : ReadingFunctionBase<GetRuleAndExecutionInformation, GetRuleAndExecutionInformation.Request, GetRuleAndExecutionInformation.Response>
{
    private GetRuleAndExecutionInformation()
    {
    }

    /// <summary>
    /// Input parameters for GetRuleAndExecutionInformation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Rule to retrieve the information.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Rule to retrieve the information.
        /// </summary>
        public Guid Id { get; }
    }

    /// <summary>
    /// One record returned by GetRuleAndExecutionInformation.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The Natural Key Identifier of the Rule. Maximum length: 255
        /// </summary>
        public string? NId { get; init; }

        /// <summary>
        /// The name assigned to the Rule. Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Rule. Maximum length: 255
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// Flag indicating if the Rule has been activated or not.
        /// </summary>
        public bool? IsActive { get; init; }

        /// <summary>
        /// Flag indicating if the Rule is recurring or not.
        /// </summary>
        public bool? IsRecurring { get; init; }

        /// <summary>
        /// Indicates the date and time of the previous execution of the Rule.
        /// </summary>
        public DateTimeOffset? LastRun { get; init; }

        /// <summary>
        /// Denotes the number of rows that are marked to be cleaned from the most recent rule execution.
        /// </summary>
        public int? NumberOfRows { get; init; }

        /// <summary>
        /// Indicates the status of the previous rule execution. Is one of the following: 0 = Failure, 1 =
        /// Success.
        /// </summary>
        public ResultType? Result { get; init; }

        /// <summary>
        /// Indicates the scheduled date and time for the next execution of rule.
        /// </summary>
        public DateTimeOffset? NextRun { get; init; }

        /// <summary>
        /// Flag indicating if the Rule is defined by the system or not.
        /// </summary>
        public bool? IsSystemDefined { get; init; }

        /// <summary>
        /// Flag indicating if the Rule has a cleaning condition or not.
        /// </summary>
        public bool? IsCleaningConditionPresent { get; init; }

        /// <summary>
        /// The primary key of the rule.
        /// </summary>
        public Guid? Id { get; init; }

        /// <summary>
        /// Indicates the current status of rule execution. Is one of the following: 1 = Locked, 2 =
        /// InProgress, 3 = Completed, 4 = Aborted, 5 = Enabled, 6 = Disabled.
        /// </summary>
        public ApplicationLogStatusType? Status { get; init; }

        /// <summary>
        /// Indicates the duration of the previous rule execution. Maximum length: 255
        /// </summary>
        public string? Duration { get; init; }

        /// <summary>
        /// Indicates the TimeZone for the Schedule. Maximum length: 255
        /// </summary>
        public string? TimeZone { get; init; }
    }
}
