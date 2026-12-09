# MasterData

**项目事实：** 以下覆盖 OP2307 参考手册及发布模型中已核对的 MasterData 接口。实体和读取函数取自各 App 手册 `Entities`、`Reading Functions`。公开命令取自 `Public Commands` 及 `OP2307_Code` 的 `Commands/Published`，复合命令另按 App 手册核对。

下表的 272 个实体入口对应 134 个类型，位于 `Librarys/<功能块>/Entities`。在 `Apps/<App>` 下可以找到该 App 的实体查询集合、Command 和 Reading Function。App 自有契约位于 `Apps/<App>/Contracts`，功能块与平台的辅助类型位于 `Librarys/<来源>`。表内按本域统计的 Reading Function 可同时被其他域使用。

| App | OData 实体入口 | 公开 Command | Reading Function |
|---|---:|---:|---:|
| `ApplicationLog` | 3 | 12 | 1 |
| `AuditTrail` | 2 | 8 | 0 |
| `Automation` | 7 | 38 | 7 |
| `Barcode` | 3 | 9 | 0 |
| `BPFlow` | 10 | 33 | 2 |
| `Defect` | 8 | 31 | 4 |
| `DefectEquipment` | 2 | 2 | 0 |
| `DEFECTExt` | 0 | 1 | 0 |
| `DefectMaterial` | 3 | 3 | 1 |
| `Document` | 4 | 25 | 5 |
| `Equipment` | 14 | 64 | 4 |
| `EquipmentAllocation` | 3 | 5 | 0 |
| `EquipmentHistorian` | 0 | 1 | 0 |
| `EquipmentLabeling` | 4 | 1 | 0 |
| `HazardAndSafety` | 6 | 22 | 9 |
| `Label` | 4 | 21 | 1 |
| `Material` | 5 | 36 | 0 |
| `MaterialIssuing` | 5 | 8 | 0 |
| `MaterialLabeling` | 4 | 2 | 0 |
| `OPCTasks` | 7 | 6 | 0 |
| `OPCUAConnect` | 4 | 4 | 3 |
| `OPCUAHandshakeForPR` | 2 | 0 | 0 |
| `Personnel` | 4 | 15 | 2 |
| `PICore` | 40 | 69 | 11 |
| `PIEquipment` | 6 | 3 | 1 |
| `PIInteroperability` | 0 | 4 | 0 |
| `PIMaterial` | 1 | 7 | 0 |
| `PIOrder` | 3 | 0 | 0 |
| `PIProcessDefinition` | 1 | 1 | 0 |
| `ProcessHistorian` | 4 | 0 | 0 |
| `ProductionHistory` | 1 | 0 | 0 |
| `QEMigration` | 3 | 1 | 0 |
| `Sampling` | 10 | 9 | 0 |
| `SBTask` | 6 | 32 | 0 |
| `Scale` | 3 | 5 | 1 |
| `SearchTask` | 5 | 2 | 0 |
| `Signals` | 3 | 16 | 0 |
| `SistarTask` | 4 | 3 | 0 |
| `StepFlow` | 5 | 14 | 2 |
| `Task` | 5 | 20 | 0 |
| `UDM` | 19 | 39 | 2 |
| `WIForOPCUA` | 7 | 2 | 1 |
| `WITask` | 5 | 2 | 1 |
| `WorkInstruction` | 37 | 66 | 11 |
| 合计 | 272 | 642 | 69 |

## 查询和调用

```csharp
using Apps = Opcenter.Sdk.Apps;
using Opcenter.Sdk.Apps.Material.Commands;
using Opcenter.Sdk.Apps.UDM.ReadingFunctions;

var materials = await Apps.MaterialApp.Materials.Queryable()
    .Where(material => material.NId == "MAT-001")
    .Includes(material => material.MaterialGroups)
    .ToListAsync();

var result = await CreateMaterial.SendCommand(new { NId = "MAT-002", Revision = "A" });

var items = await RF_GetBoMItemsAndMaterialInfos.QueryAsync(
    new RF_GetBoMItemsAndMaterialInfos.Request { BoM_id = billOfMaterialsId },
    new Dictionary<string, string> { ["top"] = "20" });
```

**当前证据限制：** 下列四个类型有功能块模型依据，可以承载数据。其独立 App 读取入口待核实，各工厂开放的集、命令和函数以部署的 `$metadata`、`$openapi` 及账号权限为准。

- `Opcenter.Sdk.Librarys.ATN_MS.Entities.VersionHistory`
- `Opcenter.Sdk.Librarys.CT_MS.Entities.ControlSystemStatusMapping`
- `Opcenter.Sdk.Librarys.Read_Chn.Entities.FormulaInfo`
- `Opcenter.Sdk.Librarys.SGN_MS.Entities.SignalRuleTemplate`
