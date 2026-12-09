namespace Opcenter.Sdk.OperationalData.Commands.EquipmentAllocation;

/// <summary>
/// This command will add an EquipmentAllocationProperties Facet to all Equipments Entities, to add allocation
/// properties.
/// </summary>
[OpcenterApp(OpcenterApps.EquipmentAllocation)]
public sealed class EquipmentAllocation_MigrateEquipmentCreateAllocationProperties
    : AppCommandBase<EquipmentAllocation_MigrateEquipmentCreateAllocationProperties, EquipmentAllocation_MigrateEquipmentCreateAllocationProperties.Request, EquipmentAllocation_MigrateEquipmentCreateAllocationProperties.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public EquipmentAllocation_MigrateEquipmentCreateAllocationProperties(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for EquipmentAllocation_MigrateEquipmentCreateAllocationProperties.
    /// </summary>
    public sealed class Request
    {
    }

    /// <summary>
    /// The result returned by EquipmentAllocation_MigrateEquipmentCreateAllocationProperties.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The number of Equipments that were successfully extended.
        /// </summary>
        public int? NbProcessed { get; init; }

        /// <summary>
        /// The number of Equipments that failed to be extended.
        /// </summary>
        public int? NbFailed { get; init; }
    }
}
