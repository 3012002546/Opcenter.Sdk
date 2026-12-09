namespace Opcenter.Sdk.OperationalData.Commands.MaterialIssuing;

/// <summary>
/// Handles the execution steps of a Production Task. The command will:
/// </summary>
[OpcenterApp(OpcenterApps.MaterialIssuing)]
public sealed class ProduceMaterialFromTask
    : AppCommandBase<ProduceMaterialFromTask, ProduceMaterialFromTask.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ProduceMaterialFromTask(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ProduceMaterialFromTask.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="taskId">
        /// The Task Id of the Task for which the MTU is produced.
        /// </param>
        public Request(Guid taskId)
        {
            TaskId = taskId;
        }

        /// <summary>
        /// The Task Id of the Task for which the MTU is produced.
        /// </summary>
        public Guid TaskId { get; }
    }
}
