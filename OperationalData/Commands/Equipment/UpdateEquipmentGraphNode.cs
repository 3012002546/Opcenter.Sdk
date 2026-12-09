namespace Opcenter.Sdk.OperationalData.Commands.Equipment;

/// <summary>
/// Synchronizes the Equipment Graph Node with the Equipment Graph Node Configuration.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class UpdateEquipmentGraphNode
    : AppCommandBase<UpdateEquipmentGraphNode, UpdateEquipmentGraphNode.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateEquipmentGraphNode(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateEquipmentGraphNode.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="equipmentGraphNodeConfigurationId">
        /// The primary key identifier of the Equipment Graph Node Configuration.
        /// </param>
        public Request(Guid equipmentGraphNodeConfigurationId)
        {
            EquipmentGraphNodeConfigurationId = equipmentGraphNodeConfigurationId;
        }

        /// <summary>
        /// The primary key identifier of the Equipment Graph Node Configuration.
        /// </summary>
        public Guid EquipmentGraphNodeConfigurationId { get; }
    }
}
