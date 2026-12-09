using Opcenter.Sdk.MasterData.Entitys.Types.SGN_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.Signals;

/// <summary>
/// Updates a Signal Rule.
/// </summary>
[OpcenterApp(OpcenterApps.Signals)]
public sealed class UpdateSignalRule
    : AppCommandBase<UpdateSignalRule, UpdateSignalRule.Request, UpdateSignalRule.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateSignalRule(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateSignalRule.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Signal Rule to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Signal Rule to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The name assigned to the Signal Rule. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Signal Rule. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// List of the Signal Rule Configurations to be added.
        /// </summary>
        public List<SignalRuleConfigurationParameterType>? SignalRuleConfiguration { get; init; }

        /// <summary>
        /// The source type of the Signal Rule. Maximum length: 25
        /// </summary>
        public string? SignalType { get; init; }

        /// <summary>
        /// The Execution History management defined for the current Signal Rule. Possible values are: Never,
        /// Always, OnlyError.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.SGN_MS.Contracts.ExecutionHistoryEnum? ExecutionHistory { get; init; }
    }

    /// <summary>
    /// The result returned by UpdateSignalRule.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of the primary key identifiers of the added Signal Rule Configuration.
        /// </summary>
        public List<Guid>? SignalRuleConfigurationIds { get; init; }
    }
}
