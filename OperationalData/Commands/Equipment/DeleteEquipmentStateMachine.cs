namespace Opcenter.Sdk.OperationalData.Commands.Equipment;

/// <summary>
/// Deletes the Equipment State Machine indentified by the id passed as input.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class DeleteEquipmentStateMachine
    : AppCommandBase<DeleteEquipmentStateMachine, DeleteEquipmentStateMachine.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteEquipmentStateMachine(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteEquipmentStateMachine.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="equipmentStateMachineId">
        /// The primary key identifier of the Equipment State Machine entity to be deleted.
        /// </param>
        public Request(Guid equipmentStateMachineId)
        {
            EquipmentStateMachineId = equipmentStateMachineId;
        }

        /// <summary>
        /// The primary key identifier of the Equipment State Machine entity to be deleted.
        /// </summary>
        public Guid EquipmentStateMachineId { get; }
    }
}
