using Opcenter.Sdk.Librarys.PICore_OP.Entities;
using global::SqlSugar;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class PICore_OPMappings : OpcenterEntityMappings
{
    private static readonly string ToWorkOrder = ToParent(
        nameof(WorkOrderHeaderParameter.WorkOrder_Id),
        nameof(WorkOrderHeaderParameter.WorkOrder_IsDeleted));

    private static readonly string ToOperation = ToParent(
        nameof(WorkOrderOperationActualMaterial.WorkOrderOperation_Id),
        nameof(WorkOrderOperationActualMaterial.WorkOrderOperation_IsDeleted));

    private static readonly string ToActualMaterial = ToParent(
        nameof(ActualMaterialMTU.WorkOrderOperationActualMaterial_Id),
        nameof(ActualMaterialMTU.WorkOrderOperationActualMaterial_IsDeleted));

    private static readonly string ToMaterialRequirement = ToParent(
        nameof(MaterialRequirementMTU.WorkOrderOperationMaterialRequirement_Id),
        nameof(MaterialRequirementMTU.WorkOrderOperationMaterialRequirement_IsDeleted));

    // EXPR schema export, Sheet1 rows 274–285 and the structural matches documented in PICore_OP.SqlSugar.md.
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(ActualMaterialMTU)] = "dbo.ActualMaterialMTU__1871174980",
        [typeof(InspectionOrderToWorkOrder)] = "dbo.InspectionOrderToWo_158989701",
        [typeof(MaterialRequirementMTU)] = "dbo.MaterialRequiremen_2042899922",
        [typeof(WorkOrderHeaderParameter)] = "dbo.WorkOrderHeaderPar_1415093556",
        [typeof(WorkOrderOperationActualEquipment)] = "dbo.WorkOrderOperation_1945809747",
        [typeof(WorkOrderOperationActualMaterial)] = "dbo.WorkOrderOperation_1724462461",
        [typeof(WorkOrderOperationEquipmentRequirement)] = "dbo.WorkOrderOperationEq_36425342",
        [typeof(WorkOrderOperationInspectionRequirement)] = "dbo.WorkOrderOperationI_705622714",
        [typeof(WorkOrderOperationParameterSpecification)] = "dbo.WorkOrderOperation_1075185191",
        [typeof(WorkOrderOperationWorkProcess)] = "dbo.WorkOrderOperation_1504451725"
    };

    protected override IReadOnlyDictionary<string, Action<EntityColumnInfo>> ColumnOverrides { get; } =
        new Dictionary<string, Action<EntityColumnInfo>>
        {
            [nameof(Entity.ConcurrencyToken)] = column => column.IsIgnore = true,
            [nameof(WorkOrderHeaderParameter.ParameterNId)] = column => column.IsNullable = true,
            [nameof(WorkOrderOperationEquipmentRequirement.IsMain)] = column => column.IsNullable = true,
            [nameof(Entity.OptimisticVersion)] = column =>
            {
                column.IsNullable = false;
                column.IsOnlyIgnoreInsert = true;
                column.IsOnlyIgnoreUpdate = true;
            }
        };

    protected override IReadOnlySet<(Type Entity, string Property)> OwnedProperties { get; } =
        new HashSet<(Type, string)>
        {
            (typeof(ActualMaterialMTU), nameof(ActualMaterialMTU.Quantity)),
            (typeof(MaterialRequirementMTU), nameof(MaterialRequirementMTU.Quantity)),
            (typeof(WorkOrderOperationActualMaterial), nameof(WorkOrderOperationActualMaterial.Quantity))
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(ActualMaterialMTU), nameof(ActualMaterialMTU.WorkOrderOperationActualMaterial))] = ToActualMaterial,
            [(typeof(InspectionOrderToWorkOrder), nameof(InspectionOrderToWorkOrder.WorkOrder))] = ToWorkOrder,
            [(typeof(MaterialRequirementMTU), nameof(MaterialRequirementMTU.WorkOrderOperationMaterialRequirement))] = ToMaterialRequirement,
            [(typeof(WorkOrderHeaderParameter), nameof(WorkOrderHeaderParameter.WorkOrder))] = ToWorkOrder,
            [(typeof(WorkOrderOperationActualEquipment), nameof(WorkOrderOperationActualEquipment.WorkOrderOperation))] = ToOperation,
            [(typeof(WorkOrderOperationActualMaterial), nameof(WorkOrderOperationActualMaterial.WorkOrderOperation))] = ToOperation,
            [(typeof(WorkOrderOperationActualMaterial), nameof(WorkOrderOperationActualMaterial.ActualMaterialMTUs))] = ToChildren(
                nameof(ActualMaterialMTU.WorkOrderOperationActualMaterial_Id),
                nameof(ActualMaterialMTU.WorkOrderOperationActualMaterial_IsDeleted)),
            [(typeof(WorkOrderOperationEquipmentRequirement), nameof(WorkOrderOperationEquipmentRequirement.WorkOrderOperation))] = ToOperation,
            [(typeof(WorkOrderOperationInspectionRequirement), nameof(WorkOrderOperationInspectionRequirement.WorkOrderOperationMaterialRequirement))] =
                ToMaterialRequirement,
            [(typeof(WorkOrderOperationParameterSpecification), nameof(WorkOrderOperationParameterSpecification.WorkOrderOperation))] =
                ToOperation,
            [(typeof(WorkOrderOperationWorkProcess), nameof(WorkOrderOperationWorkProcess.WorkOrderOperation))] = ToOperation
        };
}
