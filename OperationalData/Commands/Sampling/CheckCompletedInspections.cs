namespace Opcenter.Sdk.OperationalData.Commands.Sampling;

/// <summary>
/// This command checks completed inspections inside the container, and returns response if any of them
/// pending.
/// </summary>
[OpcenterApp(OpcenterApps.Sampling)]
public sealed class CheckCompletedInspections
    : AppCommandBase<CheckCompletedInspections, CheckCompletedInspections.Request, CheckCompletedInspections.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CheckCompletedInspections(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CheckCompletedInspections.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="taskId">
        /// The identifier of the Inspection Task that triggered the command.
        /// </param>
        public Request(Guid taskId)
        {
            TaskId = taskId;
        }

        /// <summary>
        /// The identifier of the Inspection Task that triggered the command.
        /// </summary>
        public Guid TaskId { get; }
    }

    /// <summary>
    /// The result returned by CheckCompletedInspections.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// Returns the Inspection Status.
        /// </summary>
        public bool? IsInspectionPending { get; init; }
    }
}
