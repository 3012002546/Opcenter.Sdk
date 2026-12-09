namespace Opcenter.Sdk.MasterData.Commands.Automation;

/// <summary>
/// Fires an event to activate the Automation Gateway Channel configuration to the Automation Gateways Server.
/// </summary>
[OpcenterApp(OpcenterApps.Automation)]
public sealed class ActivateAutomationChannel
    : AppCommandBase<ActivateAutomationChannel, ActivateAutomationChannel.Request, ActivateAutomationChannel.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ActivateAutomationChannel(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ActivateAutomationChannel.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="isFullActivate">
        /// True if the Activation implies a full activation.
        /// </param>
        public Request(bool isFullActivate)
        {
            IsFullActivate = isFullActivate;
        }

        /// <summary>
        /// True if the Activation implies a full activation.
        /// </summary>
        public bool IsFullActivate { get; }
    }

    /// <summary>
    /// The result returned by ActivateAutomationChannel.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identitifer of the Activation History.
        /// </summary>
        public Guid? ActivationHistoryId { get; init; }
    }
}
