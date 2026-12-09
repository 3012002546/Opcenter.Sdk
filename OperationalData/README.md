# OperationalData

**项目事实：** 本目录覆盖 OP2307 已核对的 201 个 App 实体查询入口、574 个公开域 Command、27 个 App 公开复合 Command 和 52 个 Reading Function。来源为 IMA「微信用户的知识库」中的「西门子OP2307」，逐项依据为 App Reference Guide、功能块 Reference Guide 和对应的 `OP2307_Code` 发布类型。

实体按功能块放在 `Entitys/<功能块>`。同一实体的其他 App 投影放在 `Entitys/<功能块>/Apps/<App>`。辅助类型放在 `Entitys/Types`。Command 和 Reading Function 分别放在 `Commands/<App>` 和 `ReadingFunctions/<App>`。命名空间与目录对应。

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

## 查询和调用

```csharp
using Opcenter.Sdk.OperationalData.Commands.PIOrder;
using Opcenter.Sdk.OperationalData.Entitys.PIOrder_OP;
using Opcenter.Sdk.OperationalData.ReadingFunctions.PIOrder;

var orders = await Order.Queryable()
    .Where(order => order.NId == orderNId)
    .ToListAsync();

var result = await CreateOrder.SendCommand(new CreateOrder.Request(orderNId));

var overview = await RF_GetOrderMaterialDetails.QueryAsync(
    new { OrderNId = orderNId },
    new Dictionary<string, string> { ["top"] = "20" });
```

实体查询、Command 和 Reading Function 共用 `OpcenterSdk.Configure` 与 Token。Command 支持 `CallCommand` 和 `SendCommand`。Command 和 Reading Function 的字段与对应 App 的公开类型一致。

**当前证据限制：** 入口和字段以 OP2307 发布资料为依据。目标部署的 App、权限、可用入口及创建订单所需的业务条件，以实际 `$metadata`、`$openapi` 和现场配置为准。
