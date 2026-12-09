namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// Add a list of StateMachine to an EquipmentType
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class AddEquipmentTypeStateMachines
    : AppCommandBase<AddEquipmentTypeStateMachines, AddEquipmentTypeStateMachines.Request, AddEquipmentTypeStateMachines.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AddEquipmentTypeStateMachines(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AddEquipmentTypeStateMachines.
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
        /// The list of natural key identifier of the State Machines.
        /// </summary>
        public List<string>? StateMachineNIds { get; init; }
    }

    /// <summary>
    /// The result returned by AddEquipmentTypeStateMachines.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of primary key identifier of the Equipment Type State Machines that have been created.
        /// </summary>
        public List<Guid>? EquipmentTypeStateMachineIds { get; init; }
    }
}
