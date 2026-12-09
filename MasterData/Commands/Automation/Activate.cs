namespace Opcenter.Sdk.MasterData.Commands.Automation;

/// <summary>
/// Fires an event to activate the Automation Gateway configuration to the Automation Gateways server.
/// </summary>
[OpcenterApp(OpcenterApps.Automation)]
public sealed class Activate
    : AppCommandBase<Activate, Activate.Request, Activate.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public Activate(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for Activate.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="isFullActivate">
        /// Notifies the Automation Gateway server to execute a full or delta activate.
        /// </param>
        public Request(bool isFullActivate)
        {
            IsFullActivate = isFullActivate;
        }

        /// <summary>
        /// Notifies the Automation Gateway server to execute a full or delta activate.
        /// </summary>
        public bool IsFullActivate { get; }
    }

    /// <summary>
    /// The result returned by Activate.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identitifer of the Activation History.
        /// </summary>
        public Guid? ActivationHistoryId { get; init; }
    }
}
