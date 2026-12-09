using SistarDriver = Opcenter.Sdk.Librarys.SistarDriver.Entities;
using TSK_MS = Opcenter.Sdk.Librarys.TSK_MS.Entities;

namespace Opcenter.Sdk.Apps;

/// <summary>
/// Entity sets published by the SistarTask App.
/// </summary>
public static class SistarTaskApp
{
    /// <summary>
    /// Queries the AutomationMessage entity set.
    /// </summary>
    public static ODataEntitySet<SistarDriver.AutomationMessage> AutomationMessages { get; } = new(OpcenterApps.SistarTask, nameof(SistarDriver.AutomationMessage));

    /// <summary>
    /// Queries the TaskContextDefinition entity set.
    /// </summary>
    public static ODataEntitySet<TSK_MS.TaskContextDefinition> TaskContextDefinitions { get; } = new(OpcenterApps.SistarTask, nameof(TSK_MS.TaskContextDefinition));

    /// <summary>
    /// Queries the TaskContextDefinitionUserField entity set.
    /// </summary>
    public static ODataEntitySet<TSK_MS.TaskContextDefinitionUserField> TaskContextDefinitionUserFields { get; } = new(OpcenterApps.SistarTask, nameof(TSK_MS.TaskContextDefinitionUserField));

    /// <summary>
    /// Queries the TaskDefinitionParameter entity set.
    /// </summary>
    public static ODataEntitySet<TSK_MS.TaskDefinitionParameter> TaskDefinitionParameters { get; } = new(OpcenterApps.SistarTask, nameof(TSK_MS.TaskDefinitionParameter));

    /// <summary>
    /// Queries the TaskDefinition entity set.
    /// </summary>
    public static ODataEntitySet<TSK_MS.TaskDefinition> TaskDefinitions { get; } = new(OpcenterApps.SistarTask, nameof(TSK_MS.TaskDefinition));
}
