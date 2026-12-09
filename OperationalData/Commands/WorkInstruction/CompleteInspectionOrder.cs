namespace Opcenter.Sdk.OperationalData.Commands.WorkInstruction;

/// <summary>
/// Changes Status of Inspection Order to Complete
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class CompleteInspectionOrder
    : AppCommandBase<CompleteInspectionOrder, CompleteInspectionOrder.Request, CompleteInspectionOrder.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CompleteInspectionOrder(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CompleteInspectionOrder.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="inspectionOrderId">
        /// Selected Inspection Order to be completed.
        /// </param>
        public Request(Guid inspectionOrderId)
        {
            InspectionOrderId = inspectionOrderId;
        }

        /// <summary>
        /// Selected Inspection Order to be completed.
        /// </summary>
        public Guid InspectionOrderId { get; }
    }

    /// <summary>
    /// The result returned by CompleteInspectionOrder.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The identifier of the inspection order.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
