namespace Opcenter.Sdk.MasterData.Commands.OPCUAConnect;

/// <summary>
/// Unbinds one or more Automation Node Types from an Equipment Type.
/// </summary>
[OpcenterApp(OpcenterApps.OPCUAConnect)]
public sealed class OPCUAConnect_DisassociateAutomationNodeTypesFromEquipmentType
    : AppCommandBase<OPCUAConnect_DisassociateAutomationNodeTypesFromEquipmentType, OPCUAConnect_DisassociateAutomationNodeTypesFromEquipmentType.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public OPCUAConnect_DisassociateAutomationNodeTypesFromEquipmentType(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for OPCUAConnect_DisassociateAutomationNodeTypesFromEquipmentType.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="equipmentTypeId">
        /// The primary key identifier of the Equipment Type.
        /// </param>
        /// <param name="automationNodeTypeNIds">
        /// The list of the natural identifiers of the Automation Node Types that must be unbound from the
        /// Equipment Type.
        /// </param>
        public Request(Guid equipmentTypeId, List<string> automationNodeTypeNIds)
        {
            ArgumentNullException.ThrowIfNull(automationNodeTypeNIds);

            EquipmentTypeId = equipmentTypeId;
            AutomationNodeTypeNIds = automationNodeTypeNIds;
        }

        /// <summary>
        /// The primary key identifier of the Equipment Type.
        /// </summary>
        public Guid EquipmentTypeId { get; }

        /// <summary>
        /// The list of the natural identifiers of the Automation Node Types that must be unbound from the
        /// Equipment Type.
        /// </summary>
        public List<string> AutomationNodeTypeNIds { get; }
    }
}
