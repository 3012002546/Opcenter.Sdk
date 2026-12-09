namespace Opcenter.Sdk.OperationalData.Commands.OPCUAHandshakeForPR;

/// <summary>
/// Evaluate the connection between the MES and the shopfloor. The command retrieve one active Automation Node
/// Instance with Automation Node Type AutomationNodeTypeNId. Check if the Automation Node Instance is
/// communicating with the Shoopfloor through the active associated Automation Channel using the Automation
/// Node Instance parameter 'Heartbeat'. When the shoopfloor and the MES are communicating correctly, the
/// 'Heartbeat' parameter is set to False by the shoopfloor, otherwise it's set to True. When the 'Heartbeat'
/// parameter is retrieved as False is set to True by the command. Two different event for the connected
/// Automation Entities and the disconnected AutomationEntities are fired. An AutomationWrite of the Connected
/// Instances is performed. The check is performed every minute.
/// </summary>
[OpcenterApp(OpcenterApps.OPCUAHandshakeForPR)]
public sealed class OPCHeartBeat
    : AppCommandBase<OPCHeartBeat, OPCHeartBeat.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public OPCHeartBeat(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for OPCHeartBeat.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="automationNodeTypeNId">
        /// - Maximum length: 255
        /// </param>
        public Request(string automationNodeTypeNId)
        {
            ArgumentNullException.ThrowIfNull(automationNodeTypeNId);

            AutomationNodeTypeNId = automationNodeTypeNId;
        }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string AutomationNodeTypeNId { get; }
    }
}
