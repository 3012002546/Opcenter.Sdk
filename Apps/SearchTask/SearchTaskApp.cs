using SearchTask_Task = Opcenter.Sdk.Librarys.TSK_OP.Entities.Task;
using SearchTask_TaskContextDefinition = Opcenter.Sdk.Librarys.TSK_MS.Entities.TaskContextDefinition;
using SearchTask_TaskContextDefinitionUserField = Opcenter.Sdk.Librarys.TSK_MS.Entities.TaskContextDefinitionUserField;
using SearchTask_TaskDefinition = Opcenter.Sdk.Librarys.TSK_MS.Entities.TaskDefinition;
using SearchTask_TaskDefinitionParameter = Opcenter.Sdk.Librarys.TSK_MS.Entities.TaskDefinitionParameter;
using SearchTask_TaskType = Opcenter.Sdk.Librarys.TSK_MS.Entities.TaskType;

namespace Opcenter.Sdk.Apps;

/// <summary>
/// Entity sets published by the SearchTask App.
/// </summary>
public static class SearchTaskApp
{
    /// <summary>
    /// Queries the SearchTask_TaskContextDefinition entity set.
    /// </summary>
    public static ODataEntitySet<SearchTask_TaskContextDefinition> TaskContextDefinitions { get; } = new(OpcenterApps.SearchTask, nameof(SearchTask_TaskContextDefinition));

    /// <summary>
    /// Queries the SearchTask_TaskContextDefinitionUserField entity set.
    /// </summary>
    public static ODataEntitySet<SearchTask_TaskContextDefinitionUserField> TaskContextDefinitionUserFields { get; } = new(OpcenterApps.SearchTask, nameof(SearchTask_TaskContextDefinitionUserField));

    /// <summary>
    /// Queries the SearchTask_TaskDefinitionParameter entity set.
    /// </summary>
    public static ODataEntitySet<SearchTask_TaskDefinitionParameter> TaskDefinitionParameters { get; } = new(OpcenterApps.SearchTask, nameof(SearchTask_TaskDefinitionParameter));

    /// <summary>
    /// Queries the SearchTask_TaskDefinition entity set.
    /// </summary>
    public static ODataEntitySet<SearchTask_TaskDefinition> TaskDefinitions { get; } = new(OpcenterApps.SearchTask, nameof(SearchTask_TaskDefinition));

    /// <summary>
    /// Queries the SearchTask_Task entity set.
    /// </summary>
    public static ODataEntitySet<SearchTask_Task> Tasks { get; } = new(OpcenterApps.SearchTask, nameof(SearchTask_Task));

    /// <summary>
    /// Queries the SearchTask_TaskType entity set.
    /// </summary>
    public static ODataEntitySet<SearchTask_TaskType> TaskTypes { get; } = new(OpcenterApps.SearchTask, nameof(SearchTask_TaskType));
}
