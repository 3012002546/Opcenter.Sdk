namespace Opcenter.Sdk.MasterData.Commands.EquipmentAllocation;

/// <summary>
/// This command will add an EquipmentAllocationPropertiesConfiguration Facet to all EquipmentConfigurations,
/// to add allocation properties.
/// </summary>
[OpcenterApp(OpcenterApps.EquipmentAllocation)]
public sealed class EquipmentAllocation_MigrateEquipmentCreateAllocationPropertiesConfigurations
    : AppCommandBase<EquipmentAllocation_MigrateEquipmentCreateAllocationPropertiesConfigurations, EquipmentAllocation_MigrateEquipmentCreateAllocationPropertiesConfigurations.Request, EquipmentAllocation_MigrateEquipmentCreateAllocationPropertiesConfigurations.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public EquipmentAllocation_MigrateEquipmentCreateAllocationPropertiesConfigurations(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for EquipmentAllocation_MigrateEquipmentCreateAllocationPropertiesConfigurations.
    /// </summary>
    public sealed class Request
    {
    }

    /// <summary>
    /// The result returned by EquipmentAllocation_MigrateEquipmentCreateAllocationPropertiesConfigurations.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The number of EquipmentConfigurations that were successfully extended.
        /// </summary>
        public int? NbProcessed { get; init; }

        /// <summary>
        /// The number of EquipmentConfigurations that failed to be extended.
        /// </summary>
        public int? NbFailed { get; init; }
    }
}
