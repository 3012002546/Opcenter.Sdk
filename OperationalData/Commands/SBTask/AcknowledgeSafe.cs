namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// Manages the OnAcknowledge events coming from SIMATIC IT BIL.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class AcknowledgeSafe
    : AppCommandBase<AcknowledgeSafe, AcknowledgeSafe.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AcknowledgeSafe(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AcknowledgeSafe.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="acknowledgeEventArgs">
        /// The data required by the Control System in order to fill the body of the Acknowledge event
        /// message.
        /// </param>
        /// <param name="xMLMessage">
        /// The XMLMessage content the full notification message in XML format Maximum length: Max
        /// </param>
        public Request(
            Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.AcknowledgeEventArgs acknowledgeEventArgs,
            string xMLMessage)
        {
            ArgumentNullException.ThrowIfNull(acknowledgeEventArgs);
            ArgumentNullException.ThrowIfNull(xMLMessage);

            AcknowledgeEventArgs = acknowledgeEventArgs;
            XMLMessage = xMLMessage;
        }

        /// <summary>
        /// The data required by the Control System in order to fill the body of the Acknowledge event
        /// message.
        /// </summary>
        public global::Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.AcknowledgeEventArgs AcknowledgeEventArgs { get; }

        /// <summary>
        /// The XMLMessage content the full notification message in XML format Maximum length: Max
        /// </summary>
        public string XMLMessage { get; }
    }
}
