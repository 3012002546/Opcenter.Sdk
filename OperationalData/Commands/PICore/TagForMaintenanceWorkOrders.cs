namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// This Command starts the maintenance process of a list of Work Order. It does not perform anything by
/// itself but it triggers Post-Actions that are responsible for the maintenance actions on a Work Order: such
/// as cleaning Entities related to the given Work Order, for example.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class TagForMaintenanceWorkOrders
    : AppCommandBase<TagForMaintenanceWorkOrders, TagForMaintenanceWorkOrders.Request, TagForMaintenanceWorkOrders.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public TagForMaintenanceWorkOrders(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for TagForMaintenanceWorkOrders.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="ids">
        /// The list of primary key identifiers of the Work Orders.
        /// </param>
        public Request(List<Guid> ids)
        {
            ArgumentNullException.ThrowIfNull(ids);

            Ids = ids;
        }

        /// <summary>
        /// The list of primary key identifiers of the Work Orders.
        /// </summary>
        public List<Guid> Ids { get; }
    }

    /// <summary>
    /// The result returned by TagForMaintenanceWorkOrders.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of successfully processed Ids
        /// </summary>
        public List<Guid>? IdsProcessed { get; init; }
    }
}
