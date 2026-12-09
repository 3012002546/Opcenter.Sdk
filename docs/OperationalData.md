# OperationalData

**项目事实：** OperationalData 域覆盖 OP2307 已核对的 201 个 App 实体查询入口、574 个公开域 Command、27 个 App 公开复合 Command 和 52 个 Reading Function。来源为 IMA「微信用户的知识库」中的「西门子OP2307」，逐项依据为 App Reference Guide、功能块 Reference Guide 和对应的 `OP2307_Code` 发布类型。

下表的 201 个实体入口对应 113 个类型，位于 `Librarys/<功能块>/Entities`。在 `Apps/<App>` 下可以找到该 App 的实体查询集合、Command 和 Reading Function。App 自有契约位于 `Apps/<App>/Contracts`，功能块与平台的辅助类型位于 `Librarys/<来源>`。表内按本域统计的 Reading Function 可同时被其他域使用。

| App | OData 实体入口 | 公开 Command | Reading Function |
|---|---:|---:|---:|
| `ApplicationLog` | 3 | 3 | 3 |
| `APSInterface` | 0 | 3 | 0 |
| `Automation` | 1 | 0 | 1 |
| `Barcode` | 2 | 4 | 0 |
| `BPFlow` | 10 | 20 | 3 |
| `Equipment` | 7 | 20 | 0 |
| `EquipmentAllocation` | 1 | 4 | 0 |
| `EquipmentHistorian` | 0 | 1 | 0 |
| `EquipmentLabeling` | 0 | 1 | 0 |
| `Label` | 2 | 7 | 0 |
| `Material` | 13 | 79 | 0 |
| `MaterialIssuing` | 7 | 24 | 6 |
| `MaterialLabeling` | 0 | 5 | 0 |
| `OPCTasks` | 6 | 0 | 1 |
| `OPCUAConnect` | 2 | 1 | 1 |
| `OPCUAHandshakeForPR` | 7 | 20 | 0 |
| `PICore` | 50 | 89 | 19 |
| `PIEquipment` | 3 | 4 | 1 |
| `PIInteroperability` | 2 | 17 | 0 |
| `PIMaterial` | 5 | 23 | 2 |
| `PIOrder` | 7 | 16 | 2 |
| `PRAPSIntegration` | 0 | 1 | 0 |
| `ProcessHistorian` | 1 | 2 | 0 |
| `ProductionHistory` | 3 | 3 | 1 |
| `Quality` | 0 | 8 | 0 |
| `QualityConfiguration` | 0 | 1 | 0 |
| `Sampling` | 8 | 15 | 0 |
| `SBTask` | 11 | 63 | 0 |
| `Scale` | 2 | 6 | 0 |
| `SearchTask` | 1 | 1 | 0 |
| `SistarTask` | 1 | 20 | 0 |
| `StepFlow` | 3 | 4 | 2 |
| `Task` | 6 | 33 | 2 |
| `UDM` | 12 | 46 | 0 |
| `WaitTask` | 0 | 1 | 0 |
| `WITask` | 5 | 2 | 0 |
| `WorkInstruction` | 20 | 54 | 8 |
| 合计 | 201 | 601 | 52 |

## 工单查询入口

**项目事实：** `WorkOrder`、`WorkOrderOperation`、`WorkOrderUserField` 的 CLR 类型各定义一次，位于 `Opcenter.Sdk.Librarys.UDM_OP.Entities`。下表列出这组三个实体在 SDK 中的查询入口。依据为 OP2307 对应 App Reference Guide 的 Entities 章节和 SDK 原有的 App 投影。

| App | 可用入口 | 可展开的工单集合 | 可展开的工序集合 |
|---|---|---|---|
| UDM、SBTask | WorkOrders、WorkOrderOperations、WorkOrderUserFields | WorkOrderOperations、UserFields | WorkOrderOperationMaterialRequirements、UserFields |
| PICore、MaterialIssuing | WorkOrders、WorkOrderOperations | WorkOrderOperations | WorkOrderOperationMaterialRequirements |
| Sampling、OPCUAHandshakeForPR | WorkOrders、WorkOrderOperations | WorkOrderOperations | 无 |
| EquipmentAllocation | WorkOrders | 无 | — |

```csharp
using Apps = Opcenter.Sdk.Apps;
using Opcenter.Sdk.Librarys.UDM_OP.Entities;

List<WorkOrder> orders = await Apps.PICoreApp.WorkOrders.Queryable()
    .Where(order => order.NId == "WO-001")
    .Includes(order => order.WorkOrderOperations)
    .ToListAsync();

var userFields = await Apps.SBTaskApp.WorkOrderUserFields.Queryable()
    .Where(field => field.WorkOrder_Id == orderId)
    .ToListAsync();
```

查询指定 App 的工单时，在其 `WorkOrders` 集合上调用 `Queryable()` 或 `GetRemoteEntitiesAsync(...)`。例如，`Apps.EquipmentAllocationApp.WorkOrders.Queryable()` 请求 `EquipmentAllocation/odata/EquipmentAllocation_WorkOrder`。直接调用 `WorkOrder.Queryable()` 默认查询 UDM。强类型表达式按入口校验字段，原始 OData 查询字符串与字典由调用方按 App 契约提供。

**通用规则：** ORM 可显式登记共享类型。把 OData 结果同步到本地时，应依据实际返回的字段更新，省略的导航不能当作清空关系的指令。

## 查询和调用

```csharp
using Apps = Opcenter.Sdk.Apps;
using Opcenter.Sdk.Apps.PIOrder.Commands;
using Opcenter.Sdk.Apps.PIOrder.ReadingFunctions;

var orders = await Apps.PIOrderApp.Orders.Queryable()
    .Where(order => order.NId == orderNId)
    .ToListAsync();

var result = await CreateOrder.SendCommand(new CreateOrder.Request(orderNId));

var overview = await RF_GetOrderMaterialDetails.QueryAsync(
    new { OrderNId = orderNId },
    new Dictionary<string, string> { ["top"] = "20" });
```

实体查询、Command 和 Reading Function 共用 `OpcenterSdk.Configure` 与 Token。Command 支持 `CallCommand` 和 `SendCommand`。Command 和 Reading Function 的字段与对应 App 的公开类型一致。

**当前证据限制：** 入口和字段以 OP2307 发布资料为依据。目标部署的 App、权限、可用入口及创建订单所需的业务条件，以实际 `$metadata`、`$openapi` 和现场配置为准。
