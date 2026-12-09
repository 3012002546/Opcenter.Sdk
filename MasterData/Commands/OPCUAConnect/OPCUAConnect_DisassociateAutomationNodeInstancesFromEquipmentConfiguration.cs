namespace Opcenter.Sdk.MasterData.Commands.OPCUAConnect;

/// <summary>
/// Unbinds one or more Automation Node Instances from an Equipment Configuration.
/// </summary>
[OpcenterApp(OpcenterApps.OPCUAConnect)]
public sealed class OPCUAConnect_DisassociateAutomationNodeInstancesFromEquipmentConfiguration
    : AppCommandBase<OPCUAConnect_DisassociateAutomationNodeInstancesFromEquipmentConfiguration, OPCUAConnect_DisassociateAutomationNodeInstancesFromEquipmentConfiguration.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public OPCUAConnect_DisassociateAutomationNodeInstancesFromEquipmentConfiguration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for OPCUAConnect_DisassociateAutomationNodeInstancesFromEquipmentConfiguration.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="equipmentConfigurationId">
        /// The primary key identifier of the Equipment Configuration.
        /// </param>
        /// <param name="automationNodeInstanceNIds">
        /// The list of the natural identifiers of the Automation Node Instances that must be unbound from the
        /// Equipment Configuration.
        /// </param>
        public Request(Guid equipmentConfigurationId, List<string> automationNodeInstanceNIds)
        {
            ArgumentNullException.ThrowIfNull(automationNodeInstanceNIds);

            EquipmentConfigurationId = equipmentConfigurationId;
            AutomationNodeInstanceNIds = automationNodeInstanceNIds;
        }

        /// <summary>
        /// The primary key identifier of the Equipment Configuration.
        /// </summary>
        public Guid EquipmentConfigurationId { get; }

        /// <summary>
        /// The list of the natural identifiers of the Automation Node Instances that must be unbound from the
        /// Equipment Configuration.
        /// </summary>
        public List<string> AutomationNodeInstanceNIds { get; }
    }
}
