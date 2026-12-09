namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// This Command starts the maintenance process of a Work Order. It does no perform anything by itself but it
/// triggers Post-Actions that are responsible for the maintenance actions on a Work Order: such as cleaning
/// Entities related to the given Work Order, for example.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class TagForMaintenanceWorkOrder
    : AppCommandBase<TagForMaintenanceWorkOrder, TagForMaintenanceWorkOrder.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public TagForMaintenanceWorkOrder(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for TagForMaintenanceWorkOrder.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// The primary key identifier of the Work Order.
        /// </summary>
        public Guid? Id { get; init; }

        /// <summary>
        /// The primary key identifier of the Inspection Order.
        /// </summary>
        public Guid? InspectionOrderId { get; init; }
    }
}
