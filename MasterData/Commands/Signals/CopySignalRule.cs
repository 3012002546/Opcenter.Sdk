namespace Opcenter.Sdk.MasterData.Commands.Signals;

/// <summary>
/// Makes a copy of the given Signal Rule.
/// </summary>
[OpcenterApp(OpcenterApps.Signals)]
public sealed class CopySignalRule
    : AppCommandBase<CopySignalRule, CopySignalRule.Request, CopySignalRule.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CopySignalRule(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CopySignalRule.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Signal Rule to be copied.
        /// </param>
        /// <param name="nId">
        /// The natural key identifier of the copy of the Signal Rule. Maximum length: 112
        /// </param>
        public Request(Guid id, string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            Id = id;
            NId = nId;
        }

        /// <summary>
        /// The primary key identifier of the Signal Rule to be copied.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The natural key identifier of the copy of the Signal Rule. Maximum length: 112
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name assigned to the copy of the Signal Rule. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information of the copy of the Signal Rule. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The Execution History management defined for the current Signal Rule. Possible values are: Never,
        /// Always, OnlyError.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.SGN_MS.Contracts.ExecutionHistoryEnum? ExecutionHistory { get; init; }
    }

    /// <summary>
    /// The result returned by CopySignalRule.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the copy of the Signal Rule.
        /// </summary>
        public Guid? SignalRuleId { get; init; }
    }
}
