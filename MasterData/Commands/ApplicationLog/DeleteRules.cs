namespace Opcenter.Sdk.MasterData.Commands.ApplicationLog;

/// <summary>
/// Deletes multiple Rules
/// </summary>
[OpcenterApp(OpcenterApps.ApplicationLog)]
public sealed class DeleteRules
    : AppCommandBase<DeleteRules, DeleteRules.Request, DeleteRules.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteRules(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteRules.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="ids">
        /// The Opcenter Ids input field.
        /// </param>
        public Request(List<Guid> ids)
        {
            ArgumentNullException.ThrowIfNull(ids);

            Ids = ids;
        }

        /// <summary>
        /// The Opcenter Ids input field.
        /// </summary>
        public List<Guid> Ids { get; }
    }

    /// <summary>
    /// The result returned by DeleteRules.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The Opcenter DeletedRuleIds output field.
        /// </summary>
        public List<Guid>? DeletedRuleIds { get; init; }

        /// <summary>
        /// The Opcenter NotDeletedRuleIds output field.
        /// </summary>
        public List<Guid>? NotDeletedRuleIds { get; init; }
    }
}
