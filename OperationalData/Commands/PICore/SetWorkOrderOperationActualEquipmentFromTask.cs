namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Updates the Actual Equipment of Work Order Operation based on a related Task, setting the Actual Equipment
/// value equal to the Task Equipment value. By default, this only happens when the Task Status switches to
/// InProgress.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class SetWorkOrderOperationActualEquipmentFromTask
    : AppCommandBase<SetWorkOrderOperationActualEquipmentFromTask, SetWorkOrderOperationActualEquipmentFromTask.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetWorkOrderOperationActualEquipmentFromTask(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetWorkOrderOperationActualEquipmentFromTask.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="taskId">
        /// The primary key identifier of the Task.
        /// </param>
        public Request(Guid taskId)
        {
            TaskId = taskId;
        }

        /// <summary>
        /// The primary key identifier of the Task.
        /// </summary>
        public Guid TaskId { get; }
    }
}
