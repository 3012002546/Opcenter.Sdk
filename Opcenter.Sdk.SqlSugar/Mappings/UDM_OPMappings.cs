using Opcenter.Sdk.Librarys.UDM_OP.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class UDM_OPMappings : StandardEntityMappings
{
    private static readonly string WorkOrderToChild = ToChildren(
        nameof(WorkOrderOperation.WorkOrder_Id),
        nameof(WorkOrderOperation.WorkOrder_IsDeleted));

    private static readonly string ChildToWorkOrder = ToParent(
        nameof(WorkOrderOperation.WorkOrder_Id),
        nameof(WorkOrderOperation.WorkOrder_IsDeleted));

    private static readonly string OperationToMaterialRequirements = ToChildren(
        nameof(WorkOrderOperationMaterialRequirement.WorkOrderOperation_Id),
        nameof(WorkOrderOperationMaterialRequirement.WorkOrderOperation_IsDeleted));

    private static readonly string MaterialRequirementToOperation = ToParent(
        nameof(WorkOrderOperationMaterialRequirement.WorkOrderOperation_Id),
        nameof(WorkOrderOperationMaterialRequirement.WorkOrderOperation_IsDeleted));

    // EXPR, 对照表.xlsx, Sheet1 rows 188, 190, 191, and 193.
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(WorkOrder)] = "dbo.WorkOrder_Siemens_S_552758459",
        [typeof(WorkOrderOperation)] = "dbo.WorkOrderOperation__171792286",
        [typeof(WorkOrderOperationMaterialRequirement)] = "dbo.WorkOrderOperation_2072960688",
        [typeof(WorkOrderUserField)] = "dbo.WorkOrderUserField__677382887",
        [typeof(OperationalDataTemplateUserField)] = "dbo.OperationalDataTem_2012634328",
        [typeof(WorkOrderContext)] = "dbo.WorkOrderContext_S_1406918012",
        [typeof(WorkOrderOperationUserField)] = "dbo.WorkOrderOperationUs_34178630",
        [typeof(WorkOrderTemplate)] = "dbo.OperationalDataTem_1840320327",
        [typeof(OperationalDataTemplate)] = "dbo.OperationalDataTem_1840320327"
    };

    // EXPR, 对照表.xlsx, Sheet3 column definitions.
    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(OperationalDataTemplateUserField), nameof(OperationalDataTemplateUserField.NId))] = true,
            [(typeof(OperationalDataTemplateUserField), nameof(OperationalDataTemplateUserField.UserFieldType))] = true,
            [(typeof(WorkOrderOperationUserField), nameof(WorkOrderOperationUserField.NId))] = true,
            [(typeof(WorkOrderOperationUserField), nameof(WorkOrderOperationUserField.UserFieldType))] = true,
            [(typeof(WorkOrder), nameof(WorkOrder.NId))] = true,
            [(typeof(WorkOrderOperation), nameof(WorkOrderOperation.NId))] = true,
            [(typeof(WorkOrderUserField), nameof(WorkOrderUserField.NId))] = true,
            [(typeof(WorkOrderUserField), nameof(WorkOrderUserField.UserFieldType))] = true,
            [(typeof(OperationalDataTemplate), nameof(OperationalDataTemplate.NId))] = true,
            [(typeof(WorkOrderTemplate), nameof(WorkOrderTemplate.NId))] = true
        };

    protected override IReadOnlySet<(Type Entity, string Property)> OwnedProperties { get; } =
        new HashSet<(Type, string)>
        {
            (typeof(WorkOrder), nameof(WorkOrder.Status)),
            (typeof(WorkOrder), nameof(WorkOrder.Quantity)),
            (typeof(WorkOrderOperation), nameof(WorkOrderOperation.Status)),
            (typeof(WorkOrderOperationMaterialRequirement), nameof(WorkOrderOperationMaterialRequirement.Quantity))
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(WorkOrder), nameof(WorkOrder.WorkOrderOperations))] = WorkOrderToChild,
            [(typeof(WorkOrder), nameof(WorkOrder.UserFields))] = WorkOrderToChild,
            [(typeof(WorkOrderOperation), nameof(WorkOrderOperation.WorkOrder))] = ChildToWorkOrder,
            [(typeof(WorkOrderOperation), nameof(WorkOrderOperation.UserFields))] = ToChildren(
                nameof(WorkOrderOperationUserField.WorkOrderOperation_Id),
                nameof(WorkOrderOperationUserField.WorkOrderOperation_IsDeleted)),
            [(typeof(WorkOrderOperation), nameof(WorkOrderOperation.WorkOrderOperationMaterialRequirements))] =
                OperationToMaterialRequirements,
            [(typeof(WorkOrderOperationMaterialRequirement), nameof(WorkOrderOperationMaterialRequirement.WorkOrderOperation))] =
                MaterialRequirementToOperation,
            [(typeof(WorkOrderUserField), nameof(WorkOrderUserField.WorkOrder))] = ChildToWorkOrder,
            [(typeof(WorkOrderContext), nameof(WorkOrderContext.Task))] = ToParent(
                nameof(WorkOrderContext.Task_Id), nameof(WorkOrderContext.Task_IsDeleted)),
            [(typeof(WorkOrderOperationUserField), nameof(WorkOrderOperationUserField.WorkOrderOperation))] = ToParent(
                nameof(WorkOrderOperationUserField.WorkOrderOperation_Id), nameof(WorkOrderOperationUserField.WorkOrderOperation_IsDeleted)),
            [(typeof(OperationalDataTemplate), nameof(OperationalDataTemplate.UserFields))] = ToChildren(
                nameof(OperationalDataTemplateUserField.OperationalDataTemplate_Id), nameof(OperationalDataTemplateUserField.OperationalDataTemplate_IsDeleted)),
            [(typeof(WorkOrderTemplate), nameof(WorkOrderTemplate.UserFields))] = ToChildren(
                nameof(OperationalDataTemplateUserField.OperationalDataTemplate_Id), nameof(OperationalDataTemplateUserField.OperationalDataTemplate_IsDeleted)),
            [(typeof(OperationalDataTemplateUserField), nameof(OperationalDataTemplateUserField.OperationalDataTemplate))] = ToParent(
                nameof(OperationalDataTemplateUserField.OperationalDataTemplate_Id), nameof(OperationalDataTemplateUserField.OperationalDataTemplate_IsDeleted))
        };
}
