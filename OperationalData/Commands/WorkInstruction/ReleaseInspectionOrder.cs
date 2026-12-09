namespace Opcenter.Sdk.OperationalData.Commands.WorkInstruction;

/// <summary>
/// Release Inspection Order Command Handler
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class ReleaseInspectionOrder
    : AppCommandBase<ReleaseInspectionOrder, ReleaseInspectionOrder.Request, ReleaseInspectionOrder.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ReleaseInspectionOrder(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ReleaseInspectionOrder.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="inspectionOrderId">
        /// Selected Inspection Order to be released.
        /// </param>
        public Request(Guid inspectionOrderId)
        {
            InspectionOrderId = inspectionOrderId;
        }

        /// <summary>
        /// Selected Inspection Order to be released.
        /// </summary>
        public Guid InspectionOrderId { get; }

        /// <summary>
        /// Stores a boolean value which defines whether Work Order details will be stored in Inspection
        /// execution engine. A True value defines the details will be stored.
        /// </summary>
        public bool? InspectionOrderDetailsInEngine { get; init; }

        /// <summary>
        /// Indicates whether the system must check if mandatory quality executions are completed. If the flag
        /// is set to True, the system skips the check and if the flag does not have a value or is set to
        /// False, the system performs the check.
        /// </summary>
        public bool? SkipMandatoryExecutionsCompletedCheck { get; init; }

        /// <summary>
        /// Indicates whether the Time based inspection execution engine must be started when Inspection Order
        /// is released. A True value indicates the engine must be started.
        /// </summary>
        public bool? StartTimeBasedEngine { get; init; }
    }

    /// <summary>
    /// The result returned by ReleaseInspectionOrder.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// Selected Inspection Order to be released.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
