using WITask_Task = Opcenter.Sdk.Librarys.TSK_OP.Entities.Task;
using WITask_TaskContext = Opcenter.Sdk.Librarys.TSK_OP.Entities.TaskContext;
using WITask_TaskContextDefinition = Opcenter.Sdk.Librarys.TSK_MS.Entities.TaskContextDefinition;
using WITask_TaskContextDefinitionUserField = Opcenter.Sdk.Librarys.TSK_MS.Entities.TaskContextDefinitionUserField;
using WITask_TaskContextUserField = Opcenter.Sdk.Librarys.TSK_OP.Entities.TaskContextUserField;
using WITask_TaskDefinition = Opcenter.Sdk.Librarys.TSK_MS.Entities.TaskDefinition;
using WITask_TaskDefinitionParameter = Opcenter.Sdk.Librarys.TSK_MS.Entities.TaskDefinitionParameter;
using WITask_TaskParameter = Opcenter.Sdk.Librarys.TSK_OP.Entities.TaskParameter;
using WITask_TaskType = Opcenter.Sdk.Librarys.TSK_MS.Entities.TaskType;
using WI_TASK_OP = Opcenter.Sdk.Librarys.WI_TASK_OP.Entities;

namespace Opcenter.Sdk.Apps;

/// <summary>
/// Entity sets published by the WITask App.
/// </summary>
public static class WITaskApp
{
    /// <summary>
    /// Queries the WITask_TaskContextDefinition entity set.
    /// </summary>
    public static ODataEntitySet<WITask_TaskContextDefinition> TaskContextDefinitions { get; } = new(OpcenterApps.WITask, nameof(WITask_TaskContextDefinition));

    /// <summary>
    /// Queries the WITask_TaskContextDefinitionUserField entity set.
    /// </summary>
    public static ODataEntitySet<WITask_TaskContextDefinitionUserField> TaskContextDefinitionUserFields { get; } = new(OpcenterApps.WITask, nameof(WITask_TaskContextDefinitionUserField));

    /// <summary>
    /// Queries the WITask_TaskContext entity set.
    /// </summary>
    public static ODataEntitySet<WITask_TaskContext> TaskContexts { get; } = new(OpcenterApps.WITask, nameof(WITask_TaskContext));

    /// <summary>
    /// Queries the WITask_TaskContextUserField entity set.
    /// </summary>
    public static ODataEntitySet<WITask_TaskContextUserField> TaskContextUserFields { get; } = new(OpcenterApps.WITask, nameof(WITask_TaskContextUserField));

    /// <summary>
    /// Queries the WITask_TaskDefinitionParameter entity set.
    /// </summary>
    public static ODataEntitySet<WITask_TaskDefinitionParameter> TaskDefinitionParameters { get; } = new(OpcenterApps.WITask, nameof(WITask_TaskDefinitionParameter));

    /// <summary>
    /// Queries the WITask_TaskDefinition entity set.
    /// </summary>
    public static ODataEntitySet<WITask_TaskDefinition> TaskDefinitions { get; } = new(OpcenterApps.WITask, nameof(WITask_TaskDefinition));

    /// <summary>
    /// Queries the WITask_TaskParameter entity set.
    /// </summary>
    public static ODataEntitySet<WITask_TaskParameter> TaskParameters { get; } = new(OpcenterApps.WITask, nameof(WITask_TaskParameter));

    /// <summary>
    /// Queries the WITask_Task entity set.
    /// </summary>
    public static ODataEntitySet<WITask_Task> Tasks { get; } = new(OpcenterApps.WITask, nameof(WITask_Task));

    /// <summary>
    /// Queries the WITask_TaskType entity set.
    /// </summary>
    public static ODataEntitySet<WITask_TaskType> TaskTypes { get; } = new(OpcenterApps.WITask, nameof(WITask_TaskType));

    /// <summary>
    /// Queries the WITask_WIReference entity set.
    /// </summary>
    public static ODataEntitySet<WI_TASK_OP.WITask_WIReference> WITask_WIReferences { get; } = new(OpcenterApps.WITask, nameof(WI_TASK_OP.WITask_WIReference));
}
