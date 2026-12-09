namespace Opcenter.Sdk.MasterData.Commands.EquipmentAllocation;

/// <summary>
/// Updates extended process properties for the given Equipment Configuration. If none exists, it creates
/// empty ones. The command performs the following checks:
/// </summary>
[OpcenterApp(OpcenterApps.EquipmentAllocation)]
public sealed class EquipmentAllocation_UpdateEquipmentAllocationPropertiesConfiguration
    : AppCommandBase<EquipmentAllocation_UpdateEquipmentAllocationPropertiesConfiguration, EquipmentAllocation_UpdateEquipmentAllocationPropertiesConfiguration.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public EquipmentAllocation_UpdateEquipmentAllocationPropertiesConfiguration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for EquipmentAllocation_UpdateEquipmentAllocationPropertiesConfiguration.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The identifier of the Equipment Configuration.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The identifier of the state machine on which the system will rely on, in order to manage the
        /// allocation state of the piece of equipment (respective to this Equipment Configuration). Maximum
        /// length: 255
        /// </summary>
        public string? AllocationStateMachineNId { get; init; }

        /// <summary>
        /// The identifier of the Equipment Configuration.
        /// </summary>
        public Guid Id { get; }
    }
}
