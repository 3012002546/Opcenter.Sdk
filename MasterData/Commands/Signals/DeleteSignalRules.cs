namespace Opcenter.Sdk.MasterData.Commands.Signals;

/// <summary>
/// Deletes a list of Signal Rules.
/// </summary>
[OpcenterApp(OpcenterApps.Signals)]
public sealed class DeleteSignalRules
    : AppCommandBase<DeleteSignalRules, DeleteSignalRules.Request, DeleteSignalRules.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteSignalRules(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteSignalRules.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// The list of primary key identifiers of the Signal Rule to be deleted.
        /// </summary>
        public List<Guid>? Ids { get; init; }
    }

    /// <summary>
    /// The result returned by DeleteSignalRules.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of the primary key identifiers of the deleted Signal Rule.
        /// </summary>
        public List<Guid>? DeletedSignalRuleIds { get; init; }

        /// <summary>
        /// List of the primary key identifiers of the not deleted Signal Rule.
        /// </summary>
        public List<Guid>? NotDeletedSignalRuleIds { get; init; }
    }
}
