namespace Opcenter.Sdk.MasterData.Commands.Automation;

/// <summary>
/// Clears the configuration on the Automation Gateway Server.
/// </summary>
[OpcenterApp(OpcenterApps.Automation)]
public sealed class ResetEnvironment
    : AppCommandBase<ResetEnvironment, ResetEnvironment.Request, ResetEnvironment.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ResetEnvironment(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ResetEnvironment.
    /// </summary>
    public sealed class Request
    {
    }

    /// <summary>
    /// The result returned by ResetEnvironment.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identitifer of the Activation History.
        /// </summary>
        public Guid? ActivationHistoryId { get; init; }
    }
}
