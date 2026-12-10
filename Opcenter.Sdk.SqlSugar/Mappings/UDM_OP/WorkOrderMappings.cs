using Opcenter.Sdk.Librarys.UDM_OP.Entities;
using Opcenter.Sdk.Librarys.UDM_RF.Reading;
using global::SqlSugar;

namespace Opcenter.Sdk.SqlSugar.Mappings.UDM_OP;

internal sealed class WorkOrderMappings : OpcenterEntityMappings
{
    // Both children use the same two-column FK to the work order's (IsDeleted, Id) key.
    private const string WorkOrderToChild =
        $"[{{\"m\":\"{nameof(Entity.IsDeleted)}\",\"c\":\"{nameof(WorkOrderOperation.WorkOrder_IsDeleted)}\"}}," +
        $"{{\"m\":\"{nameof(EntityBase.Id)}\",\"c\":\"{nameof(WorkOrderOperation.WorkOrder_Id)}\"}}]";

    private const string ChildToWorkOrder =
        $"[{{\"m\":\"{nameof(WorkOrderOperation.WorkOrder_IsDeleted)}\",\"c\":\"{nameof(Entity.IsDeleted)}\"}}," +
        $"{{\"m\":\"{nameof(WorkOrderOperation.WorkOrder_Id)}\",\"c\":\"{nameof(EntityBase.Id)}\"}}]";

    // EXPR, 对照表.xlsx, Sheet1 rows 188, 190, and 193.
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(WorkOrder)] = "dbo.WorkOrder_Siemens_S_552758459",
        [typeof(WorkOrderOperation)] = "dbo.WorkOrderOperation__171792286",
        [typeof(WorkOrderUserField)] = "dbo.WorkOrderUserField__677382887"
    };

    // EXPR, 对照表.xlsx, Sheet3 column definitions.
    protected override IReadOnlyDictionary<string, Action<EntityColumnInfo>> ColumnOverrides { get; } =
        new Dictionary<string, Action<EntityColumnInfo>>
        {
            [nameof(Entity.ConcurrencyToken)] = column => column.IsIgnore = true,
            [nameof(WorkOrder.NId)] = column => column.IsNullable = true,
            [nameof(WorkOrderUserField.UserFieldType)] = column => column.IsNullable = true,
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
            (typeof(WorkOrder), nameof(WorkOrder.Status)),
            (typeof(WorkOrder), nameof(WorkOrder.Quantity)),
            (typeof(WorkOrderOperation), nameof(WorkOrderOperation.Status))
        };

    // EXPR, 对照表.xlsx, Sheet3: each value object uses two columns on the entity's table.
    protected override IEnumerable<KeyValuePair<(Type Entity, string Property), string>> OwnedColumnNames { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(StatusType), nameof(StatusType.StateMachineNId))] = "StateMachineNId.Status",
            [(typeof(StatusType), nameof(StatusType.StatusNId))] = "StatusNId.Status",
            [(typeof(QuantityType), nameof(QuantityType.UoMNId))] = "UoMNId.Quantity",
            [(typeof(QuantityType), nameof(QuantityType.QuantityValue))] = "QuantityValue.Quantity"
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(WorkOrder), nameof(WorkOrder.WorkOrderOperations))] = WorkOrderToChild,
            [(typeof(WorkOrder), nameof(WorkOrder.UserFields))] = WorkOrderToChild,
            [(typeof(WorkOrderOperation), nameof(WorkOrderOperation.WorkOrder))] = ChildToWorkOrder,
            [(typeof(WorkOrderUserField), nameof(WorkOrderUserField.WorkOrder))] = ChildToWorkOrder
        };
}
