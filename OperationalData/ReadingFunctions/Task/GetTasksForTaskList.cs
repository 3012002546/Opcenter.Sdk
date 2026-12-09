using Opcenter.Sdk.OperationalData.Entitys.Types.TSK_OP.Contracts;
using Opcenter.Sdk.OperationalData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.OperationalData.ReadingFunctions.Task;

/// <summary>
/// This reading model is to get the tasks for task list.
/// </summary>
[OpcenterApp(OpcenterApps.Task)]
public sealed class GetTasksForTaskList
    : ReadingFunctionBase<GetTasksForTaskList, GetTasksForTaskList.Request, GetTasksForTaskList.Response>
{
    private GetTasksForTaskList()
    {
    }

    /// <summary>
    /// Input parameters for GetTasksForTaskList.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="hideTasksInFinalStates">
        /// This flag is to hide or unhide the completed task.
        /// </param>
        public Request(bool hideTasksInFinalStates)
        {
            HideTasksInFinalStates = hideTasksInFinalStates;
        }

        /// <summary>
        /// This flag is to hide or unhide the completed task.
        /// </summary>
        public bool HideTasksInFinalStates { get; }

        /// <summary>
        /// The list of task context and eventually of values of releated user field to select tasks.
        /// </summary>
        public List<ContainerUserFieldParameterType>? TaskContextUserFieldValues { get; init; }
    }

    /// <summary>
    /// One record returned by GetTasksForTaskList.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The primary key identifier of the Task.
        /// </summary>
        public Guid? Id { get; init; }

        /// <summary>
        /// The natural key identifier of the Task.
        /// </summary>
        public string? NId { get; init; }

        /// <summary>
        /// The name assigned to the Task. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Task. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The natural key identifier of the Task Type.
        /// </summary>
        public string? TaskTypeNId { get; init; }

        /// <summary>
        /// The custom UI used for the execution of the task.
        /// </summary>
        public string? TaskUI { get; init; }

        /// <summary>
        /// The custom message displayed when an error occurrs during execution of the Task.
        /// </summary>
        public string? TaskMessageUI { get; init; }

        /// <summary>
        /// The natural key identifier of the Task Definition.
        /// </summary>
        public string? TaskDefinitionNId { get; init; }

        /// <summary>
        /// The revision of the Task Definition related to the Task. Maximum length: 128.
        /// </summary>
        public string? TaskDefinitionRevision { get; init; }

        /// <summary>
        /// The value of the Error Count to be set.
        /// </summary>
        public int? ErrorCount { get; init; }

        /// <summary>
        /// Defines if the Task can be skipped. The default value is True.
        /// </summary>
        public bool? IsSkippable { get; init; }

        /// <summary>
        /// The custom UI to be used for creating editing or view a specific Task.
        /// </summary>
        public string? TaskInstanceUI { get; init; }

        /// <summary>
        /// The icon used to rapresents a Task in Operator Task List.
        /// </summary>
        public string? TaskTypeIcon { get; init; }

        /// <summary>
        /// The status of the Task.
        /// </summary>
        public StatusTypeParameterType? Status { get; init; }

        /// <summary>
        /// Data that identifies a Task belonging to a Task Flow.
        /// </summary>
        public TaskFlowParameterType? TaskFlow { get; init; }

        /// <summary>
        /// If true, the Task can be repeated, otherwise it cannot be repeated.
        /// </summary>
        public bool? IsRepeatable { get; init; }

        /// <summary>
        /// If true, the Task is frozen, otherwise it is not.
        /// </summary>
        public bool IsFrozen { get; init; }

        /// <summary>
        /// The date of creation of the task.
        /// </summary>
        public DateTimeOffset? CreatedOn { get; init; }

        /// <summary>
        /// The date of the last update of the task.
        /// </summary>
        public DateTimeOffset? LastUpdatedOn { get; init; }

        /// <summary>
        /// The natural key identifier of the Equipment.
        /// </summary>
        public string? EquipmentNId { get; init; }
    }
}
