namespace Opcenter.Sdk.MasterData.Commands.Signals;

/// <summary>
/// Enables a list of Signal Rules.
/// </summary>
[OpcenterApp(OpcenterApps.Signals)]
public sealed class EnableSignalRules
    : AppCommandBase<EnableSignalRules, EnableSignalRules.Request, EnableSignalRules.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public EnableSignalRules(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for EnableSignalRules.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// The Opcenter Ids input field.
        /// </summary>
        public List<Guid>? Ids { get; init; }
    }

    /// <summary>
    /// The result returned by EnableSignalRules.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The Opcenter EnabledSignalRuleIds output field.
        /// </summary>
        public List<Guid>? EnabledSignalRuleIds { get; init; }

        /// <summary>
        /// The Opcenter NotEnabledSignalRuleIds output field.
        /// </summary>
        public List<Guid>? NotEnabledSignalRuleIds { get; init; }
    }
}
