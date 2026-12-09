using EquipmentAllocation_TaskContextDefinition = Opcenter.Sdk.Librarys.TSK_MS.Entities.TaskContextDefinition;
using EquipmentAllocation_TaskContextDefinitionUserField = Opcenter.Sdk.Librarys.TSK_MS.Entities.TaskContextDefinitionUserField;
using EquipmentAllocation_TaskDefinition = Opcenter.Sdk.Librarys.TSK_MS.Entities.TaskDefinition;
using EquipmentAllocation_WorkOrder = Opcenter.Sdk.Librarys.UDM_OP.Entities.WorkOrder;

namespace Opcenter.Sdk.Apps;

/// <summary>
/// Entity sets published by the EquipmentAllocation App.
/// </summary>
public static class EquipmentAllocationApp
{
    /// <summary>
    /// Queries the EquipmentAllocation_TaskContextDefinition entity set.
    /// </summary>
    public static ODataEntitySet<EquipmentAllocation_TaskContextDefinition> TaskContextDefinitions { get; } = new(OpcenterApps.EquipmentAllocation, nameof(EquipmentAllocation_TaskContextDefinition));

    /// <summary>
    /// Queries the EquipmentAllocation_TaskContextDefinitionUserField entity set.
    /// </summary>
    public static ODataEntitySet<EquipmentAllocation_TaskContextDefinitionUserField> TaskContextDefinitionUserFields { get; } = new(OpcenterApps.EquipmentAllocation, nameof(EquipmentAllocation_TaskContextDefinitionUserField));

    /// <summary>
    /// Queries the EquipmentAllocation_TaskDefinition entity set.
    /// </summary>
    public static ODataEntitySet<EquipmentAllocation_TaskDefinition> TaskDefinitions { get; } = new(OpcenterApps.EquipmentAllocation, nameof(EquipmentAllocation_TaskDefinition));

    /// <summary>
    /// Queries the EquipmentAllocation_WorkOrder entity set.
    /// </summary>
    public static ODataEntitySet<EquipmentAllocation_WorkOrder> WorkOrders { get; } = new(OpcenterApps.EquipmentAllocation, nameof(EquipmentAllocation_WorkOrder));
}
