namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// Add a list of StateMachine to an EquipmentConfiguration
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class AddEquipmentConfigurationStateMachines
    : AppCommandBase<AddEquipmentConfigurationStateMachines, AddEquipmentConfigurationStateMachines.Request, AddEquipmentConfigurationStateMachines.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AddEquipmentConfigurationStateMachines(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AddEquipmentConfigurationStateMachines.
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
        /// The list of natural key identifier of the State Machines.
        /// </summary>
        public List<string>? StateMachineNIds { get; init; }
    }

    /// <summary>
    /// The result returned by AddEquipmentConfigurationStateMachines.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of primary key identifier of the Equipment Configuration State Machines that have been
        /// created.
        /// </summary>
        public List<Guid>? EquipmentConfigurationStateMachineIds { get; init; }
    }
}
