namespace Opcenter.Sdk.MasterData.Commands.Signals;

/// <summary>
/// Deploys a list of Signal Rules.
/// </summary>
[OpcenterApp(OpcenterApps.Signals)]
public sealed class DeploySignalRules
    : AppCommandBase<DeploySignalRules, DeploySignalRules.Request, DeploySignalRules.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeploySignalRules(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeploySignalRules.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// The Opcenter Ids input field.
        /// </summary>
        public List<Guid>? Ids { get; init; }
    }

    /// <summary>
    /// The result returned by DeploySignalRules.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The Opcenter DeployedSignalRuleIds output field.
        /// </summary>
        public List<Guid>? DeployedSignalRuleIds { get; init; }

        /// <summary>
        /// The Opcenter NotDeployedSignalRuleIds output field.
        /// </summary>
        public List<Guid>? NotDeployedSignalRuleIds { get; init; }
    }
}
