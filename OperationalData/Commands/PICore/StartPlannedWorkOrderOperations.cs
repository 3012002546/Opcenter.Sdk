namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Start Work Order operations for which the status is equal to "Ready" and the planned start time stored in
/// PlannedStartTime property has been reached.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class StartPlannedWorkOrderOperations
    : AppCommandBase<StartPlannedWorkOrderOperations, StartPlannedWorkOrderOperations.Request, StartPlannedWorkOrderOperations.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public StartPlannedWorkOrderOperations(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for StartPlannedWorkOrderOperations.
    /// </summary>
    public sealed class Request
    {
    }

    /// <summary>
    /// The result returned by StartPlannedWorkOrderOperations.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of the identifiers of the Work Order operations that have been started.
        /// </summary>
        public List<Guid>? WorkOrderOperationIds { get; init; }
    }
}
