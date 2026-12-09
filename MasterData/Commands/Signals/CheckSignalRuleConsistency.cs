namespace Opcenter.Sdk.MasterData.Commands.Signals;

/// <summary>
/// Checks if the Signal Rule configuration is consistent.
/// </summary>
[OpcenterApp(OpcenterApps.Signals)]
public sealed class CheckSignalRuleConsistency
    : AppCommandBase<CheckSignalRuleConsistency, CheckSignalRuleConsistency.Request, CheckSignalRuleConsistency.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CheckSignalRuleConsistency(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CheckSignalRuleConsistency.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Signal Rule to be checked.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Signal Rule to be checked.
        /// </summary>
        public Guid Id { get; }
    }

    /// <summary>
    /// The result returned by CheckSignalRuleConsistency.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The check consistency result. Maximum length: Max
        /// </summary>
        public string? ErrorList { get; init; }
    }
}
