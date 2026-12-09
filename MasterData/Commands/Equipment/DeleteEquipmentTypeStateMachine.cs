namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// Delete a State Machine From Equipment Type
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class DeleteEquipmentTypeStateMachine
    : AppCommandBase<DeleteEquipmentTypeStateMachine, DeleteEquipmentTypeStateMachine.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteEquipmentTypeStateMachine(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteEquipmentTypeStateMachine.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="equipmentTypeId">
        /// The primary key identifier of the Equipment Type.
        /// </param>
        public Request(Guid equipmentTypeId)
        {
            EquipmentTypeId = equipmentTypeId;
        }

        /// <summary>
        /// The primary key identifier of the Equipment Type.
        /// </summary>
        public Guid EquipmentTypeId { get; }

        /// <summary>
        /// The primary key identifier of the Equipment Type State Machine to be deleted.
        /// </summary>
        public Guid? EquipmentTypeStateMachineId { get; init; }
    }
}
