using MAT_OP = Opcenter.Sdk.Librarys.MAT_OP.Entities;
using PICore_OP = Opcenter.Sdk.Librarys.PICore_OP.Entities;
using TSK_MS = Opcenter.Sdk.Librarys.TSK_MS.Entities;
using UDM_OP = Opcenter.Sdk.Librarys.UDM_OP.Entities;

namespace Opcenter.Sdk.Apps;

/// <summary>
/// Entity sets published by the MaterialIssuing App.
/// </summary>
public static class MaterialIssuingApp
{
    /// <summary>
    /// Queries the ActualMaterialMTU entity set.
    /// </summary>
    public static ODataEntitySet<PICore_OP.ActualMaterialMTU> ActualMaterialMTUs { get; } = new(OpcenterApps.MaterialIssuing, nameof(PICore_OP.ActualMaterialMTU));

    /// <summary>
    /// Queries the MaterialLot entity set.
    /// </summary>
    public static ODataEntitySet<MAT_OP.MaterialLot> MaterialLots { get; } = new(OpcenterApps.MaterialIssuing, nameof(MAT_OP.MaterialLot));

    /// <summary>
    /// Queries the MaterialRequirementMTU entity set.
    /// </summary>
    public static ODataEntitySet<PICore_OP.MaterialRequirementMTU> MaterialRequirementMTUs { get; } = new(OpcenterApps.MaterialIssuing, nameof(PICore_OP.MaterialRequirementMTU));

    /// <summary>
    /// Queries the TaskContextDefinition entity set.
    /// </summary>
    public static ODataEntitySet<TSK_MS.TaskContextDefinition> TaskContextDefinitions { get; } = new(OpcenterApps.MaterialIssuing, nameof(TSK_MS.TaskContextDefinition));

    /// <summary>
    /// Queries the TaskContextDefinitionUserField entity set.
    /// </summary>
    public static ODataEntitySet<TSK_MS.TaskContextDefinitionUserField> TaskContextDefinitionUserFields { get; } = new(OpcenterApps.MaterialIssuing, nameof(TSK_MS.TaskContextDefinitionUserField));

    /// <summary>
    /// Queries the TaskDefinitionParameter entity set.
    /// </summary>
    public static ODataEntitySet<TSK_MS.TaskDefinitionParameter> TaskDefinitionParameters { get; } = new(OpcenterApps.MaterialIssuing, nameof(TSK_MS.TaskDefinitionParameter));

    /// <summary>
    /// Queries the TaskDefinition entity set.
    /// </summary>
    public static ODataEntitySet<TSK_MS.TaskDefinition> TaskDefinitions { get; } = new(OpcenterApps.MaterialIssuing, nameof(TSK_MS.TaskDefinition));

    /// <summary>
    /// Queries the TaskType entity set.
    /// </summary>
    public static ODataEntitySet<TSK_MS.TaskType> TaskTypes { get; } = new(OpcenterApps.MaterialIssuing, nameof(TSK_MS.TaskType));

    /// <summary>
    /// Queries the WorkOrderOperationActualMaterial entity set.
    /// </summary>
    public static ODataEntitySet<PICore_OP.WorkOrderOperationActualMaterial> WorkOrderOperationActualMaterials { get; } = new(OpcenterApps.MaterialIssuing, nameof(PICore_OP.WorkOrderOperationActualMaterial));

    /// <summary>
    /// Queries the WorkOrderOperationMaterialRequirement entity set.
    /// </summary>
    public static ODataEntitySet<UDM_OP.WorkOrderOperationMaterialRequirement> WorkOrderOperationMaterialRequirements { get; } = new(OpcenterApps.MaterialIssuing, nameof(UDM_OP.WorkOrderOperationMaterialRequirement));

    /// <summary>
    /// Queries the WorkOrderOperation entity set.
    /// </summary>
    public static ODataEntitySet<UDM_OP.WorkOrderOperation> WorkOrderOperations { get; } = new(OpcenterApps.MaterialIssuing, nameof(UDM_OP.WorkOrderOperation));

    /// <summary>
    /// Queries the WorkOrder entity set.
    /// </summary>
    public static ODataEntitySet<UDM_OP.WorkOrder> WorkOrders { get; } = new(OpcenterApps.MaterialIssuing, nameof(UDM_OP.WorkOrder));
}
