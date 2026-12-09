namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// Delete a State Machine From Equipment Configuration
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class DeleteEquipmentConfigurationStateMachine
    : AppCommandBase<DeleteEquipmentConfigurationStateMachine, DeleteEquipmentConfigurationStateMachine.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteEquipmentConfigurationStateMachine(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteEquipmentConfigurationStateMachine.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="equipmentConfigurationId">
        /// The primary key identifier of the Equipment Configuration.
        /// </param>
        public Request(Guid equipmentConfigurationId)
        {
            EquipmentConfigurationId = equipmentConfigurationId;
        }

        /// <summary>
        /// The primary key identifier of the Equipment Configuration.
        /// </summary>
        public Guid EquipmentConfigurationId { get; }

        /// <summary>
        /// The primary key identifier of the Equipment Configuration State Machine to be deleted.
        /// </summary>
        public Guid? EquipmentConfigurationStateMachineId { get; init; }
    }
}
