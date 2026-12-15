# PICore_OP 的 SqlSugar 映射

适配项目使用 `SqlSugarCore 5.1.4.167`。应用继续通过 `AddOpcenterMappings()` 注册，在本次范围内按工单和物料需求实体进行数据库读取。

## 表与关系

**项目事实：** 《对照表.xlsx》导出的 EXPR 库结构显示，下列 10 张 PICore 表及 UDM 物料需求表的主键均为非自增、非空的 `Id uniqueidentifier`。每条父关系由可空的 `bigint` 删除标记和可空的 `uniqueidentifier` ID 组成，指向父表唯一键 `(IsDeleted, Id)`。Sheet4 中的相关外键均已启用且未受信任。

| 实体 | EXPR 物理表（dbo） | 父实体 | 工作簿依据 |
| --- | --- | --- | --- |
| ActualMaterialMTU | `ActualMaterialMTU__1871174980` | WorkOrderOperationActualMaterial | Sheet1 274，Sheet3 677–697，Sheet4 26–27 |
| InspectionOrderToWorkOrder | `InspectionOrderToWo_158989701` | WorkOrder | Sheet2 398，Sheet3 8484–8499，Sheet4 1300–1301 |
| MaterialRequirementMTU | `MaterialRequiremen_2042899922` | WorkOrderOperationMaterialRequirement | Sheet1 275，Sheet3 10480–10500，Sheet4 1616–1617 |
| WorkOrderHeaderParameter | `WorkOrderHeaderPar_1415093556` | WorkOrder | Sheet1 278，Sheet3 21455–21481，Sheet4 3392–3393 |
| WorkOrderOperationActualEquipment | `WorkOrderOperation_1945809747` | WorkOrderOperation | Sheet2 993，Sheet3 21817–21837，Sheet4 3446–3447 |
| WorkOrderOperationActualMaterial | `WorkOrderOperation_1724462461` | WorkOrderOperation | Sheet1 280，Sheet3 21772–21800，Sheet4 3440–3441 |
| WorkOrderOperationEquipmentRequirement | `WorkOrderOperationEq_36425342` | WorkOrderOperation | Sheet1 281，Sheet3 21937–21959，Sheet4 3466–3467 |
| WorkOrderOperationInspectionRequirement | `WorkOrderOperationI_705622714` | WorkOrderOperationMaterialRequirement | Sheet2 1000，Sheet3 21976–21992，Sheet4 3472–3473 |
| WorkOrderOperationParameterSpecification | `WorkOrderOperation_1075185191` | WorkOrderOperation | Sheet1 284，Sheet3 21537–21570，Sheet4 3402–3403 |
| WorkOrderOperationWorkProcess | `WorkOrderOperation_1504451725` | WorkOrderOperation | Sheet1 285，Sheet3 21694–21712，Sheet4 3428–3429 |
| WorkOrderOperationMaterialRequirement（UDM_OP） | `WorkOrderOperation_2072960688` | WorkOrderOperation | Sheet1 191，Sheet3 21854–21874，Sheet4 3452–3453 |

**当前证据限制：** Sheet2 的 `MatchedTypes` 对 `InspectionOrderToWorkOrder`、`WorkOrderOperationActualEquipment` 和 `WorkOrderOperationInspectionRequirement` 的候选表均为 0。适配按 EXPR 导出中唯一吻合的列结构和外键接入这三张表，关系与 OP2307 `Siemens.SimaticIT.UAPI.OperationalData.PICore_OP.OPModel.html` 的对应实体章节吻合。目标环境部署元数据未联机核验。

- `InspectionOrderToWorkOrder` 的 `InspectionOrderNId` 和指向工单的复合外键与文档吻合。
- `WorkOrderOperationActualEquipment` 的 `ActualEquipmentNId`、`RequiredEquipmentNId`、`RequiredEquipmentGroupNId` 和指向工序的复合外键与文档吻合。
- `WorkOrderOperationInspectionRequirement` 的描述符及修订版列分别为 `nvarchar(255)` 和 `nvarchar(128)`，复合外键指向工序物料需求。对应领域关系见模型参考中的 `WorkOrderOperationInspectionRequirement Entity`。

## 列名与值对象

`Mappings/Columns/ColumnNameOverrides.cs` 统一按实体类型和属性路径保存差异列名。表、导航和 `OwnedProperties` 由各自功能块配置。显式覆盖优先，其余同表值对象列复用 `ValueObjects/OwnedColumnNames.cs`，普通标量按同名约定。

| 实体 | CLR 属性 | 物理列 |
| --- | --- | --- |
| ActualMaterialMTU | `WorkOrderOperationActualMaterial_Id` | `WorkOrderOperationA_137907620` |
| ActualMaterialMTU | `WorkOrderOperationActualMaterial_IsDeleted` | `WorkOrderOperationA_277071946` |
| MaterialRequirementMTU、WorkOrderOperationInspectionRequirement | `WorkOrderOperationMaterialRequirement_Id` | `WorkOrderOperation_1198099144` |
| MaterialRequirementMTU、WorkOrderOperationInspectionRequirement | `WorkOrderOperationMaterialRequirement_IsDeleted` | `WorkOrderOperationM_977314239` |
| WorkOrderOperationInspectionRequirement | `CharacteristicRepresentationNId` | `CharacteristicRepre_139989535` |
| WorkOrderOperationInspectionRequirement | `CharacteristicRepresentationRevision` | `CharacteristicRepr_1198744929` |

`Quantity` 直接从 `UoMNId.Quantity` 与 `QuantityValue.Quantity` 读取，后者为 `decimal(28,14)`。复合外键的删除标记字段通过 `JsonIgnore` 和发布范围标记保持在数据库适配用途。数据库允许 `WorkOrderHeaderParameter.ParameterNId` 和 `WorkOrderOperationEquipmentRequirement.IsMain` 为空。`ParameterNId` 保留现有字符串声明，`IsMain` 已按[数据库与 OData 元数据核对结果](Entity.SqlSugar.md#值类型属性的空值处理)改为 `bool?`。

物理表名和列名依据经核对的目标结构。OP2307《Development and Configuration Guide》§2.1.3.3.2 说明 Facet 的物理列名由属性与 Facet 名组合，缩名算法尚未核实。
