namespace Opcenter.Sdk.MasterData.Commands.Signals;

/// <summary>
/// Approves a list of Signal Rules.
/// </summary>
[OpcenterApp(OpcenterApps.Signals)]
public sealed class ApproveSignalRules
    : AppCommandBase<ApproveSignalRules, ApproveSignalRules.Request, ApproveSignalRules.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ApproveSignalRules(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ApproveSignalRules.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// The list of primary key identifiers of the Signal Rule to be approved.
        /// </summary>
        public List<Guid>? Ids { get; init; }
    }

    /// <summary>
    /// The result returned by ApproveSignalRules.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of the primary key identifiers of the approved Signal Rule.
        /// </summary>
        public List<Guid>? ApprovedSignalRuleIds { get; init; }

        /// <summary>
        /// List of the primary key identifiers of the not approved Signal Rule.
        /// </summary>
        public List<Guid>? NotApprovedSignalRuleIds { get; init; }
    }
}
