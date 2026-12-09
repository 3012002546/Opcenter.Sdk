using Opcenter.Sdk.MasterData.Entitys.Types.ALG_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.ApplicationLog;

/// <summary>
/// Updates a Rule.
/// </summary>
[OpcenterApp(OpcenterApps.ApplicationLog)]
public sealed class UpdateRule
    : AppCommandBase<UpdateRule, UpdateRule.Request, UpdateRule.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateRule(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateRule.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Rule to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Rule to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// Name to be updated for the Rule. Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Rule to be updated. Maximum length: 512
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// CleaningCondition for the Rule.
        /// </summary>
        public CleaningConditionParameterType? CleaningCondition { get; init; }

        /// <summary>
        /// Schedule for the Rule.
        /// </summary>
        public ScheduleParameterType? Schedule { get; init; }
    }

    /// <summary>
    /// The result returned by UpdateRule.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Schedule.
        /// </summary>
        public Guid? ScheduleId { get; init; }

        /// <summary>
        /// The primary key identifier of the new Cleaning Condition.
        /// </summary>
        public Guid? CleaningConditionId { get; init; }

        /// <summary>
        /// The primary key identifier of the updated Rule.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
