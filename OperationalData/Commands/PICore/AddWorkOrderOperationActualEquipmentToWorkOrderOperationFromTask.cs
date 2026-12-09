namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Retrieves the EquipmentNId as saved in the EquipmentNId property of the given Task. Checks that the Task
/// exists, otherwise throws the Error 11309. If the Task has its property Assign_From_Equipment_Requirement
/// set to true, the command searches for eventual related Equipment Requirements of the Work Order Operation
/// related to the Task. Only if the property Assign_From_Equipment_Requirement is set to true, it calls the
/// command AddWorkOrderOperationActualEquipmentToWorkOrderOperation that will create the Actual Equipment. If
/// the result of the AddWorkOrderOperationActualEquipmentToWorkOrderOperation command returns an error code
/// (that isn't equal to error code 11224), it throws the error 11226.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class AddWorkOrderOperationActualEquipmentToWorkOrderOperationFromTask
    : AppCommandBase<AddWorkOrderOperationActualEquipmentToWorkOrderOperationFromTask, AddWorkOrderOperationActualEquipmentToWorkOrderOperationFromTask.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AddWorkOrderOperationActualEquipmentToWorkOrderOperationFromTask(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AddWorkOrderOperationActualEquipmentToWorkOrderOperationFromTask.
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
