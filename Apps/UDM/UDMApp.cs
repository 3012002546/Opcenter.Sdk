using EQU_MS = Opcenter.Sdk.Librarys.EQU_MS.Entities;
using EQU_OP = Opcenter.Sdk.Librarys.EQU_OP.Entities;
using MAT_MS = Opcenter.Sdk.Librarys.MAT_MS.Entities;
using MAT_Material = Opcenter.Sdk.Librarys.MAT_MS.Entities.Material;
using MAT_MaterialGroup = Opcenter.Sdk.Librarys.MAT_MS.Entities.MaterialGroup;
using MAT_MaterialTemplate = Opcenter.Sdk.Librarys.MAT_MS.Entities.MaterialTemplate;
using TSK_MS = Opcenter.Sdk.Librarys.TSK_MS.Entities;
using TSK_OP = Opcenter.Sdk.Librarys.TSK_OP.Entities;
using UDM_MS = Opcenter.Sdk.Librarys.UDM_MS.Entities;
using UDM_OP = Opcenter.Sdk.Librarys.UDM_OP.Entities;

namespace Opcenter.Sdk.Apps;

/// <summary>
/// Entity sets published by the UDM App.
/// </summary>
public static class UDMApp
{
    /// <summary>
    /// Queries the BillOfMaterials entity set.
    /// </summary>
    public static ODataEntitySet<UDM_MS.BillOfMaterials> BillOfMaterials { get; } = new(OpcenterApps.UDM, nameof(UDM_MS.BillOfMaterials));

    /// <summary>
    /// Queries the BillOfMaterialsItem entity set.
    /// </summary>
    public static ODataEntitySet<UDM_MS.BillOfMaterialsItem> BillOfMaterialsItems { get; } = new(OpcenterApps.UDM, nameof(UDM_MS.BillOfMaterialsItem));

    /// <summary>
    /// Queries the BillOfMaterialsTemplate entity set.
    /// </summary>
    public static ODataEntitySet<UDM_MS.BillOfMaterialsTemplate> BillOfMaterialsTemplates { get; } = new(OpcenterApps.UDM, nameof(UDM_MS.BillOfMaterialsTemplate));

    /// <summary>
    /// Queries the BillOfMaterialsUserField entity set.
    /// </summary>
    public static ODataEntitySet<UDM_MS.BillOfMaterialsUserField> BillOfMaterialsUserFields { get; } = new(OpcenterApps.UDM, nameof(UDM_MS.BillOfMaterialsUserField));

    /// <summary>
    /// Queries the EquipmentConfiguration entity set.
    /// </summary>
    public static ODataEntitySet<EQU_MS.EquipmentConfiguration> EquipmentConfigurations { get; } = new(OpcenterApps.UDM, nameof(EQU_MS.EquipmentConfiguration));

    /// <summary>
    /// Queries the Equipment entity set.
    /// </summary>
    public static ODataEntitySet<EQU_OP.Equipment> Equipments { get; } = new(OpcenterApps.UDM, nameof(EQU_OP.Equipment));

    /// <summary>
    /// Queries the MasterDataTemplate entity set.
    /// </summary>
    public static ODataEntitySet<UDM_MS.MasterDataTemplate> MasterDataTemplates { get; } = new(OpcenterApps.UDM, nameof(UDM_MS.MasterDataTemplate));

    /// <summary>
    /// Queries the MasterDataTemplateUserField entity set.
    /// </summary>
    public static ODataEntitySet<UDM_MS.MasterDataTemplateUserField> MasterDataTemplateUserFields { get; } = new(OpcenterApps.UDM, nameof(UDM_MS.MasterDataTemplateUserField));

    /// <summary>
    /// Queries the MAT_MaterialGroup entity set.
    /// </summary>
    public static ODataEntitySet<MAT_MaterialGroup> MaterialGroups { get; } = new(OpcenterApps.UDM, nameof(MAT_MaterialGroup));

    /// <summary>
    /// Queries the MaterialProperty entity set.
    /// </summary>
    public static ODataEntitySet<MAT_MS.MaterialProperty> MaterialProperties { get; } = new(OpcenterApps.UDM, nameof(MAT_MS.MaterialProperty));

    /// <summary>
    /// Queries the MAT_Material entity set.
    /// </summary>
    public static ODataEntitySet<MAT_Material> Materials { get; } = new(OpcenterApps.UDM, nameof(MAT_Material));

    /// <summary>
    /// Queries the MaterialTemplateProperty entity set.
    /// </summary>
    public static ODataEntitySet<MAT_MS.MaterialTemplateProperty> MaterialTemplateProperties { get; } = new(OpcenterApps.UDM, nameof(MAT_MS.MaterialTemplateProperty));

    /// <summary>
    /// Queries the MAT_MaterialTemplate entity set.
    /// </summary>
    public static ODataEntitySet<MAT_MaterialTemplate> MaterialTemplates { get; } = new(OpcenterApps.UDM, nameof(MAT_MaterialTemplate));

    /// <summary>
    /// Queries the OperationalDataTemplate entity set.
    /// </summary>
    public static ODataEntitySet<UDM_OP.OperationalDataTemplate> OperationalDataTemplates { get; } = new(OpcenterApps.UDM, nameof(UDM_OP.OperationalDataTemplate));

    /// <summary>
    /// Queries the OperationalDataTemplateUserField entity set.
    /// </summary>
    public static ODataEntitySet<UDM_OP.OperationalDataTemplateUserField> OperationalDataTemplateUserFields { get; } = new(OpcenterApps.UDM, nameof(UDM_OP.OperationalDataTemplateUserField));

    /// <summary>
    /// Queries the Operation entity set.
    /// </summary>
    public static ODataEntitySet<UDM_MS.Operation> Operations { get; } = new(OpcenterApps.UDM, nameof(UDM_MS.Operation));

    /// <summary>
    /// Queries the OperationUserField entity set.
    /// </summary>
    public static ODataEntitySet<UDM_MS.OperationUserField> OperationUserFields { get; } = new(OpcenterApps.UDM, nameof(UDM_MS.OperationUserField));

    /// <summary>
    /// Queries the TaskContextDefinition entity set.
    /// </summary>
    public static ODataEntitySet<TSK_MS.TaskContextDefinition> TaskContextDefinitions { get; } = new(OpcenterApps.UDM, nameof(TSK_MS.TaskContextDefinition));

    /// <summary>
    /// Queries the TaskContextDefinitionUserField entity set.
    /// </summary>
    public static ODataEntitySet<TSK_MS.TaskContextDefinitionUserField> TaskContextDefinitionUserFields { get; } = new(OpcenterApps.UDM, nameof(TSK_MS.TaskContextDefinitionUserField));

    /// <summary>
    /// Queries the TaskDefinitionParameter entity set.
    /// </summary>
    public static ODataEntitySet<TSK_MS.TaskDefinitionParameter> TaskDefinitionParameters { get; } = new(OpcenterApps.UDM, nameof(TSK_MS.TaskDefinitionParameter));

    /// <summary>
    /// Queries the TaskDefinition entity set.
    /// </summary>
    public static ODataEntitySet<TSK_MS.TaskDefinition> TaskDefinitions { get; } = new(OpcenterApps.UDM, nameof(TSK_MS.TaskDefinition));

    /// <summary>
    /// Queries the TaskParameter entity set.
    /// </summary>
    public static ODataEntitySet<TSK_OP.TaskParameter> TaskParameters { get; } = new(OpcenterApps.UDM, nameof(TSK_OP.TaskParameter));

    /// <summary>
    /// Queries the Task entity set.
    /// </summary>
    public static ODataEntitySet<TSK_OP.Task> Tasks { get; } = new(OpcenterApps.UDM, nameof(TSK_OP.Task));

    /// <summary>
    /// Queries the TaskType entity set.
    /// </summary>
    public static ODataEntitySet<TSK_MS.TaskType> TaskTypes { get; } = new(OpcenterApps.UDM, nameof(TSK_MS.TaskType));

    /// <summary>
    /// Queries the WorkOrderContext entity set.
    /// </summary>
    public static ODataEntitySet<UDM_OP.WorkOrderContext> WorkOrderContexts { get; } = new(OpcenterApps.UDM, nameof(UDM_OP.WorkOrderContext));

    /// <summary>
    /// Queries the WorkOrderOperationMaterialRequirement entity set.
    /// </summary>
    public static ODataEntitySet<UDM_OP.WorkOrderOperationMaterialRequirement> WorkOrderOperationMaterialRequirements { get; } = new(OpcenterApps.UDM, nameof(UDM_OP.WorkOrderOperationMaterialRequirement));

    /// <summary>
    /// Queries the WorkOrderOperation entity set.
    /// </summary>
    public static ODataEntitySet<UDM_OP.WorkOrderOperation> WorkOrderOperations { get; } = new(OpcenterApps.UDM, nameof(UDM_OP.WorkOrderOperation));

    /// <summary>
    /// Queries the WorkOrderOperationUserField entity set.
    /// </summary>
    public static ODataEntitySet<UDM_OP.WorkOrderOperationUserField> WorkOrderOperationUserFields { get; } = new(OpcenterApps.UDM, nameof(UDM_OP.WorkOrderOperationUserField));

    /// <summary>
    /// Queries the WorkOrder entity set.
    /// </summary>
    public static ODataEntitySet<UDM_OP.WorkOrder> WorkOrders { get; } = new(OpcenterApps.UDM, nameof(UDM_OP.WorkOrder));

    /// <summary>
    /// Queries the WorkOrderTemplate entity set.
    /// </summary>
    public static ODataEntitySet<UDM_OP.WorkOrderTemplate> WorkOrderTemplates { get; } = new(OpcenterApps.UDM, nameof(UDM_OP.WorkOrderTemplate));

    /// <summary>
    /// Queries the WorkOrderUserField entity set.
    /// </summary>
    public static ODataEntitySet<UDM_OP.WorkOrderUserField> WorkOrderUserFields { get; } = new(OpcenterApps.UDM, nameof(UDM_OP.WorkOrderUserField));
}
