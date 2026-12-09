namespace Opcenter.Sdk.OperationalData.Commands.WorkInstruction;

/// <summary>
/// Command handler will delete the selected Inspection order and the associated Inspection Order Operations
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class DeleteInspectionOrder
    : AppCommandBase<DeleteInspectionOrder, DeleteInspectionOrder.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteInspectionOrder(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteInspectionOrder.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="inspectionOrderId">
        /// Selected Inspection Order to be deleted.
        /// </param>
        public Request(Guid inspectionOrderId)
        {
            InspectionOrderId = inspectionOrderId;
        }

        /// <summary>
        /// Selected Inspection Order to be deleted.
        /// </summary>
        public Guid InspectionOrderId { get; }
    }
}
