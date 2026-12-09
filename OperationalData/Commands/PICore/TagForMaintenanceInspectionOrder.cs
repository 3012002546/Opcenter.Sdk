namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// This command starts the maintenance process of an Inspection Order.� It does not perform anything by
/// itself but it triggers several Post Actions that are responsible for the maintenance of an Inspection
/// Order, such as cleaning or deleting the entities related to the given Inspection Order. It triggers the
/// following Post Actions: -TagForMaintenanceQualityInspections -TagForMaintenanceInspectionOrderSample
/// -TagForMaintenanceInspectionWorkProcessesToBeDeleted -TagForMaintenanceInspectionTasks
/// -TagForMaintenanceInspectionProductionHistoryRecords
/// -TagForMaintenanceInspectionEquipmentOperationsTracking -TagForMaintenanceInspectionStepFlows
/// -TagForMaintenanceInspectionWorkInstructions
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class TagForMaintenanceInspectionOrder
    : AppCommandBase<TagForMaintenanceInspectionOrder, TagForMaintenanceInspectionOrder.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public TagForMaintenanceInspectionOrder(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for TagForMaintenanceInspectionOrder.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="inspectionOrderIds">
        /// A list of Inspection Orders to be tagged for maintenance. The property stores the identifiers of
        /// Inspection Orders.
        /// </param>
        public Request(List<Guid> inspectionOrderIds)
        {
            ArgumentNullException.ThrowIfNull(inspectionOrderIds);

            InspectionOrderIds = inspectionOrderIds;
        }

        /// <summary>
        /// A list of Inspection Orders to be tagged for maintenance. The property stores the identifiers of
        /// Inspection Orders.
        /// </summary>
        public List<Guid> InspectionOrderIds { get; }
    }
}
