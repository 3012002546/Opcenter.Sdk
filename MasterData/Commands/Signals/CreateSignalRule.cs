namespace Opcenter.Sdk.MasterData.Commands.Signals;

/// <summary>
/// Creates a Signal Rule.
/// </summary>
[OpcenterApp(OpcenterApps.Signals)]
public sealed class CreateSignalRule
    : AppCommandBase<CreateSignalRule, CreateSignalRule.Request, CreateSignalRule.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateSignalRule(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateSignalRule.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the Signal Rule. If it already exists, the operation will fail. The
        /// name assigned to the Signal Rule. Maximum length: 112
        /// </param>
        public Request(string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
        }

        /// <summary>
        /// The natural key identifier of the Signal Rule. If it already exists, the operation will fail. The
        /// name assigned to the Signal Rule. Maximum length: 112
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name assigned to the Signal Rule. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Signal Rule. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The natural key identifier of the Signal Rule. Maximum length: 255
        /// </summary>
        public string? TemplateNId { get; init; }

        /// <summary>
        /// The execution mode defined for the current Signal Rule. Possible values are: Parallel, Sequential.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.SGN_MS.Contracts.ExecutionModeEnum? ExecutionMode { get; init; }

        /// <summary>
        /// The Execution History management defined for the current Signal Rule. Possible values are: Never,
        /// Always, OnlyError.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.SGN_MS.Contracts.ExecutionHistoryEnum? ExecutionHistory { get; init; }
    }

    /// <summary>
    /// The result returned by CreateSignalRule.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Signal Rule.
        /// </summary>
        public Guid? SignalRuleId { get; init; }
    }
}
