namespace Opcenter.Sdk.OperationalData.Commands.Equipment;

/// <summary>
/// Create a list of State Machine associated to the Equipment, taking the data from the source Equipment
/// Configuration.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class CreateEquipmentStateMachines
    : AppCommandBase<CreateEquipmentStateMachines, CreateEquipmentStateMachines.Request, CreateEquipmentStateMachines.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateEquipmentStateMachines(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateEquipmentStateMachines.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="equipmentConfigurationId">
        /// The primary key identifier of the Equipment Configuration.
        /// </param>
        /// <param name="equipmentConfigurationStateMachineIds">
        /// The list of primary key identifier of the Equipment Configuration State Machines.
        /// </param>
        public Request(Guid equipmentConfigurationId, List<Guid> equipmentConfigurationStateMachineIds)
        {
            ArgumentNullException.ThrowIfNull(equipmentConfigurationStateMachineIds);

            EquipmentConfigurationId = equipmentConfigurationId;
            EquipmentConfigurationStateMachineIds = equipmentConfigurationStateMachineIds;
        }

        /// <summary>
        /// The primary key identifier of the Equipment Configuration.
        /// </summary>
        public Guid EquipmentConfigurationId { get; }

        /// <summary>
        /// The list of primary key identifier of the Equipment Configuration State Machines.
        /// </summary>
        public List<Guid> EquipmentConfigurationStateMachineIds { get; }
    }

    /// <summary>
    /// The result returned by CreateEquipmentStateMachines.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of primary key identifier of the Equipment State Machines that have been created.
        /// </summary>
        public List<Guid>? EquipmentStateMachineIds { get; init; }
    }
}
