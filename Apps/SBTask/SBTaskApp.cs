using CT_OP = Opcenter.Sdk.Librarys.CT_OP.Entities;
using Read_Chn = Opcenter.Sdk.Librarys.Read_Chn.Entities;
using TSK_MS = Opcenter.Sdk.Librarys.TSK_MS.Entities;
using TSK_OP = Opcenter.Sdk.Librarys.TSK_OP.Entities;
using UDM_OP = Opcenter.Sdk.Librarys.UDM_OP.Entities;

namespace Opcenter.Sdk.Apps;

/// <summary>
/// Entity sets published by the SBTask App.
/// </summary>
public static class SBTaskApp
{
    /// <summary>
    /// Queries the ControlTaskNotification entity set.
    /// </summary>
    public static ODataEntitySet<CT_OP.ControlTaskNotification> ControlTaskNotifications { get; } = new(OpcenterApps.SBTask, nameof(CT_OP.ControlTaskNotification));

    /// <summary>
    /// Queries the FormulaCategoryInfo entity set.
    /// </summary>
    public static ODataEntitySet<Read_Chn.FormulaCategoryInfo> FormulaCategoryInfo { get; } = new(OpcenterApps.SBTask, nameof(Read_Chn.FormulaCategoryInfo));

    /// <summary>
    /// Queries the MasterRecipeInfo entity set.
    /// </summary>
    public static ODataEntitySet<Read_Chn.MasterRecipeInfo> MasterRecipeInfo { get; } = new(OpcenterApps.SBTask, nameof(Read_Chn.MasterRecipeInfo));

    /// <summary>
    /// Queries the OperationalDataTemplate entity set.
    /// </summary>
    public static ODataEntitySet<UDM_OP.OperationalDataTemplate> OperationalDataTemplates { get; } = new(OpcenterApps.SBTask, nameof(UDM_OP.OperationalDataTemplate));

    /// <summary>
    /// Queries the OperationalDataTemplateUserField entity set.
    /// </summary>
    public static ODataEntitySet<UDM_OP.OperationalDataTemplateUserField> OperationalDataTemplateUserFields { get; } = new(OpcenterApps.SBTask, nameof(UDM_OP.OperationalDataTemplateUserField));

    /// <summary>
    /// Queries the TaskContextDefinition entity set.
    /// </summary>
    public static ODataEntitySet<TSK_MS.TaskContextDefinition> TaskContextDefinitions { get; } = new(OpcenterApps.SBTask, nameof(TSK_MS.TaskContextDefinition));

    /// <summary>
    /// Queries the TaskDefinitionParameter entity set.
    /// </summary>
    public static ODataEntitySet<TSK_MS.TaskDefinitionParameter> TaskDefinitionParameters { get; } = new(OpcenterApps.SBTask, nameof(TSK_MS.TaskDefinitionParameter));

    /// <summary>
    /// Queries the TaskDefinition entity set.
    /// </summary>
    public static ODataEntitySet<TSK_MS.TaskDefinition> TaskDefinitions { get; } = new(OpcenterApps.SBTask, nameof(TSK_MS.TaskDefinition));

    /// <summary>
    /// Queries the TaskParameter entity set.
    /// </summary>
    public static ODataEntitySet<TSK_OP.TaskParameter> TaskParameters { get; } = new(OpcenterApps.SBTask, nameof(TSK_OP.TaskParameter));

    /// <summary>
    /// Queries the Task entity set.
    /// </summary>
    public static ODataEntitySet<TSK_OP.Task> Tasks { get; } = new(OpcenterApps.SBTask, nameof(TSK_OP.Task));

    /// <summary>
    /// Queries the TaskType entity set.
    /// </summary>
    public static ODataEntitySet<TSK_MS.TaskType> TaskTypes { get; } = new(OpcenterApps.SBTask, nameof(TSK_MS.TaskType));

    /// <summary>
    /// Queries the WorkOrderOperationMaterialRequirement entity set.
    /// </summary>
    public static ODataEntitySet<UDM_OP.WorkOrderOperationMaterialRequirement> WorkOrderOperationMaterialRequirements { get; } = new(OpcenterApps.SBTask, nameof(UDM_OP.WorkOrderOperationMaterialRequirement));

    /// <summary>
    /// Queries the WorkOrderOperation entity set.
    /// </summary>
    public static ODataEntitySet<UDM_OP.WorkOrderOperation> WorkOrderOperations { get; } = new(OpcenterApps.SBTask, nameof(UDM_OP.WorkOrderOperation));

    /// <summary>
    /// Queries the WorkOrderOperationUserField entity set.
    /// </summary>
    public static ODataEntitySet<UDM_OP.WorkOrderOperationUserField> WorkOrderOperationUserFields { get; } = new(OpcenterApps.SBTask, nameof(UDM_OP.WorkOrderOperationUserField));

    /// <summary>
    /// Queries the WorkOrder entity set.
    /// </summary>
    public static ODataEntitySet<UDM_OP.WorkOrder> WorkOrders { get; } = new(OpcenterApps.SBTask, nameof(UDM_OP.WorkOrder));

    /// <summary>
    /// Queries the WorkOrderTemplate entity set.
    /// </summary>
    public static ODataEntitySet<UDM_OP.WorkOrderTemplate> WorkOrderTemplates { get; } = new(OpcenterApps.SBTask, nameof(UDM_OP.WorkOrderTemplate));

    /// <summary>
    /// Queries the WorkOrderUserField entity set.
    /// </summary>
    public static ODataEntitySet<UDM_OP.WorkOrderUserField> WorkOrderUserFields { get; } = new(OpcenterApps.SBTask, nameof(UDM_OP.WorkOrderUserField));
}
