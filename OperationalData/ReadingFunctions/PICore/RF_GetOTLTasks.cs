using Opcenter.Sdk.OperationalData.Entitys.Types.PICore.Contracts;

namespace Opcenter.Sdk.OperationalData.ReadingFunctions.PICore;

/// <summary>
/// Returns the list of Tasks based on a given Production Context.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class RF_GetOTLTasks
    : ReadingFunctionBase<RF_GetOTLTasks, RF_GetOTLTasks.Request, RF_GetOTLTasks.Response>
{
    private RF_GetOTLTasks()
    {
    }

    /// <summary>
    /// Input parameters for RF_GetOTLTasks.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="showFinalizedTasks">
        /// Boolean tag to require to retrieve the Tasks that are in a final State.
        /// </param>
        public Request(bool showFinalizedTasks)
        {
            ShowFinalizedTasks = showFinalizedTasks;
        }

        /// <summary>
        /// The Production Context.
        /// </summary>
        public List<OTLFilterParameterType>? ProductionContext { get; init; }

        /// <summary>
        /// Boolean tag to require to retrieve the Tasks that are in a final State.
        /// </summary>
        public bool ShowFinalizedTasks { get; }
    }

    /// <summary>
    /// One record returned by RF_GetOTLTasks.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The natural identifier of a Task. Maximum length: 255
        /// </summary>
        public string? NId { get; init; }

        /// <summary>
        /// The Name of a Task. Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The natural identifier of the Status of a Task. Maximum length: 255
        /// </summary>
        public string? StatusNId { get; init; }

        /// <summary>
        /// The natural identifier of the Equipment defined for a Task. Maximum length: 255
        /// </summary>
        public string? EquipmentNId { get; init; }

        /// <summary>
        /// The number of errors that have been raised during the execution of a Task.
        /// </summary>
        public int? ErrorCount { get; init; }

        /// <summary>
        /// The natural identifier of the WorkOrder related to a Task if one exists. Maximum length: 255
        /// </summary>
        public string? WorkOrderNId { get; init; }

        /// <summary>
        /// The natural identifier of the WorkOrderOperation related to a Task if one exists. Maximum length:
        /// 255
        /// </summary>
        public string? WorkOrderOperationNId { get; init; }

        /// <summary>
        /// The Sequence of the WorkOrderOperation related to a Task if one exists.
        /// </summary>
        public int? Sequence { get; init; }

        /// <summary>
        /// The WorkFlow related to a Task if one exists. Maximum length: 255
        /// </summary>
        public string? TaskFlow { get; init; }

        /// <summary>
        /// The Description of a Task. Maximum length: 255
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The primary key of a Task.
        /// </summary>
        public Guid? Id { get; init; }

        /// <summary>
        /// The name of the UI Component used to display the content of a Task. Maximum length: 255
        /// </summary>
        public string? TaskUI { get; init; }

        /// <summary>
        /// A flag indicating if a Task can be skipped.
        /// </summary>
        public bool? IsSkippable { get; init; }

        /// <summary>
        /// The natural identifier of the TaskDefinition respective to a Task. Maximum length: 255
        /// </summary>
        public string? TaskDefinitionNId { get; init; }

        /// <summary>
        /// The Revision of the TaskDefinition respective to a Task. Maximum length: 255
        /// </summary>
        public string? TaskDefinitionRevision { get; init; }

        /// <summary>
        /// The name of the UI Component used to handle the user interfaces about the operations on a Task
        /// from the Task Administration List (for example: creation of a Task). Maximum length: 255
        /// </summary>
        public string? TaskInstanceUI { get; init; }

        /// <summary>
        /// The name of the UI Component used to display the error messages related to the execution of a
        /// Task. Maximum length: 255
        /// </summary>
        public string? TaskMessageUI { get; init; }

        /// <summary>
        /// A flag indicating if a Task must be cleaned.
        /// </summary>
        public bool? ToBeCleaned { get; init; }

        /// <summary>
        /// The natural identifier of the TaskType of a Task. Maximum length: 255
        /// </summary>
        public string? TaskTypeNId { get; init; }

        /// <summary>
        /// The name of the icon of the TaskType of a Task. Maximum length: 255
        /// </summary>
        public string? TaskTypeIcon { get; init; }

        /// <summary>
        /// The maximum allowed number of execution of a Task.
        /// </summary>
        public int? MaxIterations { get; init; }

        /// <summary>
        /// The primary key of the Group of a Task.
        /// </summary>
        public Guid? IterationGroupId { get; init; }

        /// <summary>
        /// A flag indicating, in a serie of Tasks, if the process must proceed to the next Task in case of
        /// execution success.
        /// </summary>
        public bool? ContinueOnSuccess { get; init; }

        /// <summary>
        /// A flag indicating, in a serie of Tasks, if the process must proceed to the next Task in case of
        /// execution failure.
        /// </summary>
        public bool? ContinueOnFailure { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public DateTimeOffset? CreatedOn { get; init; }
    }
}
