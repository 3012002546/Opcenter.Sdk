namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Calls the Command AddWorkOrderOperationActualEquipmentToWorkOrderOperationFromTask if the Task Status
/// becomes Aborted, Canceled, Completed, Failed, or Skipped.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class ManageTaskOutcomingStatus
    : AppCommandBase<ManageTaskOutcomingStatus, ManageTaskOutcomingStatus.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ManageTaskOutcomingStatus(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ManageTaskOutcomingStatus.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="taskId">
        /// The primary key identifier of the given Task.
        /// </param>
        public Request(Guid taskId)
        {
            TaskId = taskId;
        }

        /// <summary>
        /// The primary key identifier of the given Task.
        /// </summary>
        public Guid TaskId { get; }
    }
}
