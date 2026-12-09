using OPCTasks_AutomationNode = Opcenter.Sdk.Librarys.ATN_OP.Entities.AutomationNode;
using OPCTasks_EquipmentConfigurationToAutomationNodeInstance = Opcenter.Sdk.Librarys.OPCUAConnect_MS.Entities.EquipmentConfigurationToAutomationNodeInstance;
using OPCTasks_EquipmentToAutomationNode = Opcenter.Sdk.Librarys.OPCUAConnect_OP.Entities.EquipmentToAutomationNode;
using OPCTasks_EquipmentTypeToAutomationNodeType = Opcenter.Sdk.Librarys.OPCUAConnect_MS.Entities.EquipmentTypeToAutomationNodeType;
using OPCTasks_Task = Opcenter.Sdk.Librarys.TSK_OP.Entities.Task;
using OPCTasks_TaskContext = Opcenter.Sdk.Librarys.TSK_OP.Entities.TaskContext;
using OPCTasks_TaskContextDefinition = Opcenter.Sdk.Librarys.TSK_MS.Entities.TaskContextDefinition;
using OPCTasks_TaskContextDefinitionUserField = Opcenter.Sdk.Librarys.TSK_MS.Entities.TaskContextDefinitionUserField;
using OPCTasks_TaskContextUserField = Opcenter.Sdk.Librarys.TSK_OP.Entities.TaskContextUserField;
using OPCTasks_TaskDefinition = Opcenter.Sdk.Librarys.TSK_MS.Entities.TaskDefinition;
using OPCTasks_TaskDefinitionParameter = Opcenter.Sdk.Librarys.TSK_MS.Entities.TaskDefinitionParameter;
using OPCTasks_TaskParameter = Opcenter.Sdk.Librarys.TSK_OP.Entities.TaskParameter;
using OPCTasks_TaskType = Opcenter.Sdk.Librarys.TSK_MS.Entities.TaskType;

namespace Opcenter.Sdk.Apps;

/// <summary>
/// Entity sets published by the OPCTasks App.
/// </summary>
public static class OPCTasksApp
{
    /// <summary>
    /// Queries the OPCTasks_AutomationNode entity set.
    /// </summary>
    public static ODataEntitySet<OPCTasks_AutomationNode> AutomationNodes { get; } = new(OpcenterApps.OPCTasks, nameof(OPCTasks_AutomationNode));

    /// <summary>
    /// Queries the OPCTasks_EquipmentConfigurationToAutomationNodeInstance entity set.
    /// </summary>
    public static ODataEntitySet<OPCTasks_EquipmentConfigurationToAutomationNodeInstance> EquipmentConfigurationToAutomationNodeInstances { get; } = new(OpcenterApps.OPCTasks, nameof(OPCTasks_EquipmentConfigurationToAutomationNodeInstance));

    /// <summary>
    /// Queries the OPCTasks_EquipmentToAutomationNode entity set.
    /// </summary>
    public static ODataEntitySet<OPCTasks_EquipmentToAutomationNode> EquipmentToAutomationNodes { get; } = new(OpcenterApps.OPCTasks, nameof(OPCTasks_EquipmentToAutomationNode));

    /// <summary>
    /// Queries the OPCTasks_EquipmentTypeToAutomationNodeType entity set.
    /// </summary>
    public static ODataEntitySet<OPCTasks_EquipmentTypeToAutomationNodeType> EquipmentTypeToAutomationNodeTypes { get; } = new(OpcenterApps.OPCTasks, nameof(OPCTasks_EquipmentTypeToAutomationNodeType));

    /// <summary>
    /// Queries the OPCTasks_TaskContextDefinition entity set.
    /// </summary>
    public static ODataEntitySet<OPCTasks_TaskContextDefinition> TaskContextDefinitions { get; } = new(OpcenterApps.OPCTasks, nameof(OPCTasks_TaskContextDefinition));

    /// <summary>
    /// Queries the OPCTasks_TaskContextDefinitionUserField entity set.
    /// </summary>
    public static ODataEntitySet<OPCTasks_TaskContextDefinitionUserField> TaskContextDefinitionUserFields { get; } = new(OpcenterApps.OPCTasks, nameof(OPCTasks_TaskContextDefinitionUserField));

    /// <summary>
    /// Queries the OPCTasks_TaskContext entity set.
    /// </summary>
    public static ODataEntitySet<OPCTasks_TaskContext> TaskContexts { get; } = new(OpcenterApps.OPCTasks, nameof(OPCTasks_TaskContext));

    /// <summary>
    /// Queries the OPCTasks_TaskContextUserField entity set.
    /// </summary>
    public static ODataEntitySet<OPCTasks_TaskContextUserField> TaskContextUserFields { get; } = new(OpcenterApps.OPCTasks, nameof(OPCTasks_TaskContextUserField));

    /// <summary>
    /// Queries the OPCTasks_TaskDefinitionParameter entity set.
    /// </summary>
    public static ODataEntitySet<OPCTasks_TaskDefinitionParameter> TaskDefinitionParameters { get; } = new(OpcenterApps.OPCTasks, nameof(OPCTasks_TaskDefinitionParameter));

    /// <summary>
    /// Queries the OPCTasks_TaskDefinition entity set.
    /// </summary>
    public static ODataEntitySet<OPCTasks_TaskDefinition> TaskDefinitions { get; } = new(OpcenterApps.OPCTasks, nameof(OPCTasks_TaskDefinition));

    /// <summary>
    /// Queries the OPCTasks_TaskParameter entity set.
    /// </summary>
    public static ODataEntitySet<OPCTasks_TaskParameter> TaskParameters { get; } = new(OpcenterApps.OPCTasks, nameof(OPCTasks_TaskParameter));

    /// <summary>
    /// Queries the OPCTasks_Task entity set.
    /// </summary>
    public static ODataEntitySet<OPCTasks_Task> Tasks { get; } = new(OpcenterApps.OPCTasks, nameof(OPCTasks_Task));

    /// <summary>
    /// Queries the OPCTasks_TaskType entity set.
    /// </summary>
    public static ODataEntitySet<OPCTasks_TaskType> TaskTypes { get; } = new(OpcenterApps.OPCTasks, nameof(OPCTasks_TaskType));
}
