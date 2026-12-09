namespace Opcenter.Sdk.MasterData.Commands.Signals;

/// <summary>
/// Disables a list of Signal Rules.
/// </summary>
[OpcenterApp(OpcenterApps.Signals)]
public sealed class DisableSignalRules
    : AppCommandBase<DisableSignalRules, DisableSignalRules.Request, DisableSignalRules.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DisableSignalRules(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DisableSignalRules.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// The Opcenter Ids input field.
        /// </summary>
        public List<Guid>? Ids { get; init; }
    }

    /// <summary>
    /// The result returned by DisableSignalRules.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The Opcenter DisabledSignalRuleIds output field.
        /// </summary>
        public List<Guid>? DisabledSignalRuleIds { get; init; }

        /// <summary>
        /// The Opcenter NotDisabledSignalRuleIds output field.
        /// </summary>
        public List<Guid>? NotDisabledSignalRuleIds { get; init; }
    }
}
