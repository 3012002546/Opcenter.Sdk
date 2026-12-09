namespace Opcenter.Sdk.OperationalData.Commands.OPCUAConnect;

/// <summary>
/// Updates the associations between Equipment and Association Nodes according to the changes that have been
/// made in configuration environment.
/// </summary>
[OpcenterApp(OpcenterApps.OPCUAConnect)]
public sealed class OPCUAConnect_SynchronizeAssociationBetweenEquipmentAndAutomationNodes
    : AppCommandBase<OPCUAConnect_SynchronizeAssociationBetweenEquipmentAndAutomationNodes, OPCUAConnect_SynchronizeAssociationBetweenEquipmentAndAutomationNodes.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public OPCUAConnect_SynchronizeAssociationBetweenEquipmentAndAutomationNodes(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for OPCUAConnect_SynchronizeAssociationBetweenEquipmentAndAutomationNodes.
    /// </summary>
    public sealed class Request
    {
    }
}
