using EQU_OP = Opcenter.Sdk.Librarys.EQU_OP.Entities;
using TSK_MS = Opcenter.Sdk.Librarys.TSK_MS.Entities;
using TSK_OP = Opcenter.Sdk.Librarys.TSK_OP.Entities;

namespace Opcenter.Sdk.Apps;

/// <summary>
/// Entity sets published by the Task App.
/// </summary>
public static class TaskApp
{
    /// <summary>
    /// Queries the Equipment entity set.
    /// </summary>
    public static ODataEntitySet<EQU_OP.Equipment> Equipments { get; } = new(OpcenterApps.Task, nameof(EQU_OP.Equipment));

    /// <summary>
    /// Queries the TaskContextDefinition entity set.
    /// </summary>
    public static ODataEntitySet<TSK_MS.TaskContextDefinition> TaskContextDefinitions { get; } = new(OpcenterApps.Task, nameof(TSK_MS.TaskContextDefinition));

    /// <summary>
    /// Queries the TaskContextDefinitionUserField entity set.
    /// </summary>
    public static ODataEntitySet<TSK_MS.TaskContextDefinitionUserField> TaskContextDefinitionUserFields { get; } = new(OpcenterApps.Task, nameof(TSK_MS.TaskContextDefinitionUserField));

    /// <summary>
    /// Queries the TaskContext entity set.
    /// </summary>
    public static ODataEntitySet<TSK_OP.TaskContext> TaskContexts { get; } = new(OpcenterApps.Task, nameof(TSK_OP.TaskContext));

    /// <summary>
    /// Queries the TaskContextUserField entity set.
    /// </summary>
    public static ODataEntitySet<TSK_OP.TaskContextUserField> TaskContextUserFields { get; } = new(OpcenterApps.Task, nameof(TSK_OP.TaskContextUserField));

    /// <summary>
    /// Queries the TaskDefinitionParameter entity set.
    /// </summary>
    public static ODataEntitySet<TSK_MS.TaskDefinitionParameter> TaskDefinitionParameters { get; } = new(OpcenterApps.Task, nameof(TSK_MS.TaskDefinitionParameter));

    /// <summary>
    /// Queries the TaskDefinition entity set.
    /// </summary>
    public static ODataEntitySet<TSK_MS.TaskDefinition> TaskDefinitions { get; } = new(OpcenterApps.Task, nameof(TSK_MS.TaskDefinition));

    /// <summary>
    /// Queries the TaskParameter entity set.
    /// </summary>
    public static ODataEntitySet<TSK_OP.TaskParameter> TaskParameters { get; } = new(OpcenterApps.Task, nameof(TSK_OP.TaskParameter));

    /// <summary>
    /// Queries the Task entity set.
    /// </summary>
    public static ODataEntitySet<TSK_OP.Task> Tasks { get; } = new(OpcenterApps.Task, nameof(TSK_OP.Task));

    /// <summary>
    /// Queries the TaskType entity set.
    /// </summary>
    public static ODataEntitySet<TSK_MS.TaskType> TaskTypes { get; } = new(OpcenterApps.Task, nameof(TSK_MS.TaskType));

    /// <summary>
    /// Queries the WorkflowGateway entity set.
    /// </summary>
    public static ODataEntitySet<TSK_OP.WorkflowGateway> WorkflowGateways { get; } = new(OpcenterApps.Task, nameof(TSK_OP.WorkflowGateway));
}
