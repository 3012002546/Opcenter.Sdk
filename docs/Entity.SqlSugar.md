# Opcenter 实体的 SqlSugar 映射范围

**项目事实：** 对照 EXPR 库《对照表.xlsx》的实体全名、列和外键，已登记 261 个实体。各功能块各用一份映射文件，直接放在 `Mappings` 目录下。文件登记物理表、导航、数据库可空性和同表值对象父属性。公共值对象子列由 `Mappings/ValueObjects/OwnedColumnNames.cs` 按已核对的类型和子属性解析，`Design.Model` 的物理列为 `Model.Design`。特殊物理列统一维护在 `Mappings/Columns/ColumnNameOverrides.cs`。核心 SDK 维持无 SqlSugar 依赖，适配包使用 `5.1.4.167`。

实体归属有三类证据。201 项有工作簿中的实体全名对应，56 项通过 OP 模型及列和外键结构确认，4 项通过 OP 继承结构与子类的已知存储表确认。结构匹配项应在目标部署中复核实体归属。已登记实体使用经核对的非自增 `Id` 主键。已登记的复合导航使用两个外键分量。涉及系统列、值对象和复合外键的映射用于数据库读取，OP 状态变更走原有业务入口。

## 查询与投影

带同表值对象的实体可使用完整的 `Queryable<T>().ToList()` 查询，分页、`Any()` 和 `Count()` 也可正常执行。`SqlSugarCore 5.1.4.167` 将部分列投影成原实体时仍会读取其值对象列。如果查询只需要少数列，使用匿名对象或独立 DTO 接收结果。

```csharp
var keys = db.Queryable<WorkOrder>()
    .Select(order => new { order.Id, order.NId })
    .ToList();
```

**项目事实：** `MaterialGroup.Materials` 和 `Material.MaterialGroups` 支持通过 `Includes` 加载。适配层使用关联表 `dbo.Material-To-Materia_299161986`，分别核对物料端和物料组端的 `Id` 与 `IsDeleted`。依据为《对照表.xlsx》Sheet3 第 10733–10748 行和 Sheet4 第 1656–1659 行。

```csharp
var groups = db.Queryable<MaterialGroup>()
    .Includes(group => group.Materials)
    .Where(group => group.NId == "CylinderMaterialGroup")
    .ToList();
```

**项目事实：** `Material.Properties` 支持通过 `Includes` 加载。物料的 `Id` 和 `IsDeleted` 分别匹配 `dbo.MaterialProperty_S_1277555573` 的 `Material_Id` 和 `Material_IsDeleted`。依据为《对照表.xlsx》Sheet4 第 1588–1589 行。

## 值类型属性的空值处理

**项目事实：** 以 `078a001` 为基线，按 SqlSugar 最终列映射核对 EXPR 的 `INFORMATION_SCHEMA.COLUMNS`，126 个公开实体中有 214 个普通值类型属性对应可空列。该范围包括由 PICore 单独覆盖的 `WorkOrderOperationEquipmentRequirement.IsMain`，不包含引用类型、导航、Facet 和同表值对象的子列。通过 [App 路由清单](../tests/Opcenter.Sdk.Tests/OP2307.EntitySets.txt) 定位目标部署的 `{App}/odata/$metadata`，按 EntitySet、EntityType、Property 对照可空性。下表 121 个实体的 205 个属性有 SQL 和 OData 双重可空依据，已在当前源码中改为 `T?`。调用方需重新编译并处理空值。

**项目事实：** 本次按 `IsDeleted = 0` 对 214 列逐表统计，179 列有记录且未观察到空值，35 列所在表没有有效记录。另用 SQL Server 只读构造空值行和 JSON 空值对 205 个属性逐项验证。统计只反映本次核对的数据库，不能推导业务必填性。

**当前证据限制：** 下列 9 个属性在目标部署未取得对应的 OData 属性元数据，保留原类型。需要区分数据库空值时在 SQL 查询中投影为对应可空类型，避免先读取完整实体再强制转换。

- `ATN_MS.VersionHistory.Version`
- `PIMaterial_MS.PIMaterial_MaterialPropertyAttribute.AttributeType`
- `Scale_MS.Scale_ScaleRangeConfiguration` 和 `Scale_OP.Scale_ScaleRange` 各自的 `MinValue`、`MaxValue`、`Precision`
- `WI_TASK_OP.WITask_WIReference.WorkInstructionId`

<details>
<summary>按功能块查看改为可空类型的 205 个属性</summary>

| 功能块 | 实体及受影响的属性 |
|---|---|
| ALG_MS | `Schedule`（StartDate） |
| ALG_OP | `ApplicationLog`（MessageId、Timestamp、CorrelationId） |
| ATN_MS | `AcquisitionCycle`（IsCurrent、Interval、StartingTimeKind）、`ActivationHistory`（TimeStamp、IsFullActivation、Expiration、ItemsCount）、`AutomationChannel`（IsCurrent、SecurityPolicy、MessageSecurityMode、IdentityTokenType）、`AutomationNodeInstance`（IsCurrent）、`AutomationNodeType`（IsCurrent）、`AutomationNodeTypeParameter`（DataType、IsStatic、IsPersistent） |
| BPF_MS | `ProcessContextDefinitionUserField`（UserFieldType）、`ProcessDefinition`（IsCurrent、IsExecutable）、`ProcessDefinitionParameter`（ParameterType、Direction、IsReadOnly）、`ProcessTemplate`（IsDefault、IsSystemDefined）、`ProcessTemplateParameter`（ParameterType、Direction、IsReadOnly） |
| BPF_OP | `WorkProcess`（ProcessDefinitionTimestamp、Depth）、`WorkProcessContextUserField`（UserFieldType）、`WorkProcessElement`（ElementType）、`WorkProcessFlowElementToken`（ElementId、Status、ElementType、LoopMaximum、Iteration）、`WorkProcessModel`（Timestamp）、`WorkProcessSequenceFlowToken`（SequenceFlowId、ToElementId、Status）、`WorkProcessVariable`（VariableType、Direction） |
| BRC_OP | `BarcodeHistory`（Timestamp）、`ValidationCheckHistory`（IsValid） |
| CHR_MS | `BillOfQuality`（IsCurrent）、`CharacteristicRepresentation_ESScenario`（CharReprId）、`CharacteristicSpecification`（IsCurrent、Type、Context）、`Criticality`（IsSystemDefined）、`InspectionOperation`（IsCurrent） |
| CHR_OP | `CandidateSerial`（NumberOfInspections）、`InspectionExecutionEngine`（CharacteristicRepresentationFrequencyValue、CharacteristicRepresentationRuntimeNumber、ActualCounter）、`InspectionOrderOperationWorkProcess`（WorkProcessId、TriggeredCommandChainId、InspectionCounter）、`InspectionValue`（CharacteristicType）、`RuntimeCharacteristicRepresentation`（ChrReprSampleSize、MandatoryExecutionsCompleted）、`TimeBasedInspectionExecutionEngine`（CharacteristicRepresentationFrequencyValue、ExpectedQualityExecution）、`VisualDetectedFailure`（CharacteristicType） |
| DEF_MS | `Failure`（IsCurrent） |
| DOC_MS | `Document`（IsCurrent、RepositoryType）、`DocumentEntityLink`（LinkedEntityId） |
| EQU_MS | `EquipmentConfigurationProperty`（PropertyType）、`EquipmentConfigurationPropertyAttribute`（AttributeType）、`EquipmentGraphNodeConfiguration`（OffsetX、OffsetY）、`EquipmentLevel`（Level、IsSystemDefined）、`EquipmentTypeProperty`（PropertyType）、`EquipmentTypePropertyAttribute`（AttributeType） |
| EQU_OP | `EquipmentGraphLink`（EquipmentGraphLinkConfigurationId）、`EquipmentGraphNode`（EquipmentGraphNodeConfigurationId、OffsetX、OffsetY）、`EquipmentGroup`（EquipmentGroupConfigurationId）、`EquipmentProperty`（PropertyType）、`EquipmentPropertyAttribute`（AttributeType） |
| ES_MS | `ScenarioConfiguration`（IsCurrent、ValidationPolicy）、`SignatureConfiguration`（Index） |
| HNS_MS | `ConfigurationEntityLink`（LinkedEntityId）、`HazardAndSafetyConfiguration`（IsCurrent）、`HazardAndSafetyPictogram`（Type） |
| IN_MSG_OP | `MsgQueue`（MessageId）、`OutMsgQueue`（MessageId） |
| LBM_MS | `LabelPrinter`（LabelingSystem）、`LabelTemplate`（Encoding、IsDefault） |
| LBM_OP | `LabelPrintHistory`（Timestamp、LabelTemplateId、LabelTemplateEncoding、LabelTypeId、LabelPrinterId、LabelPrinterLabelingSystem、NoOfCopies） |
| MAT_MS | `Material`（IsCurrent）、`MaterialProperty`（PropertyType）、`MaterialTemplate`（IsDefault）、`MaterialTemplateProperty`（PropertyType） |
| MAT_OP | `MaterialLotProperty`（PropertyType）、`MaterialLotTemplate`（IsDefault）、`MaterialLotTemplateProperty`（PropertyType）、`MaterialTrackingUnitAggregateProperty`（PropertyType）、`MaterialTrackingUnitAggregateTemplate`（IsDefault）、`MaterialTrackingUnitAggregateTemplateProperty`（PropertyType）、`MaterialTrackingUnitProperty`（PropertyType）、`MaterialTrackingUnitTemplate`（IsDefault）、`MaterialTrackingUnitTemplateProperty`（PropertyType） |
| PICore_MS | `OperationEquipmentSpecification`（IsMain）、`WorkMaster`（IsCurrent）、`WorkMasterOperation`（Sequence、IsInExecutionPropagation）、`WorkMasterOperationToProcessDefinition`（IsForManualExecution） |
| PICore_OP | `WorkOrderOperationEquipmentRequirement`（IsMain） |
| PIInterop_OP | `InteroperabilityData`（Timestamp）、`InteroperabilityDataProperty`（PropertyType） |
| PITnT_OP | `EquipmentOperationTracking`（EquipmentId、Timestamp）、`EquipmentOperationTrackingProperty`（PropertyType）、`EquipmentOperationTrackingPropertyAttribute`（AttributeType）、`MTUOperationTracking`（Timestamp）、`MTUOperationTrackingProperty`（PropertyType） |
| ProductionHistory_OP | `ProductionHistoryRecord`（SourceId、MessageId）、`ProductionHistoryRecordUpdateDetails`（FieldType） |
| SGN_MS | `SignalRule`（IsCurrent、ExecutionMode） |
| TSK_MS | `TaskContextDefinitionUserField`（UserFieldType）、`TaskDefinition`（IsCurrent）、`TaskDefinitionParameter`（Direction、IsReadOnly、ParameterType） |
| TSK_OP | `Task`（ErrorCount、IsSkippable）、`TaskContextUserField`（UserFieldType）、`TaskParameter`（IsReadOnly、Direction、ParameterType）、`WorkflowGateway`（ContinueCount、BlockCount、SiblingCount） |
| UDM_MS | `BillOfMaterials`（IsCurrent）、`BillOfMaterialsItem`（Sequence、UseBillOfMaterials）、`BillOfMaterialsUserField`（UserFieldType）、`MasterDataTemplateUserField`（UserFieldType）、`Operation`（IsCurrent）、`OperationUserField`（UserFieldType） |
| UDM_OP | `OperationalDataTemplateUserField`（UserFieldType）、`WorkOrderOperationUserField`（UserFieldType）、`WorkOrderUserField`（UserFieldType） |
| UDM_RF | `Counter`（IsHidden）、`NumberingPatternPart`（Sequence）、`StateMachine`（IsHidden、IsSystemDefined）、`Status`（IsHidden、IsSystemDefined、IsInitial、Outcome）、`StatusDefinition`（IsHidden、IsSystemDefined、Outcome）、`StatusTransition`（DoRaiseEvent、IsHidden、IsSystemDefined）、`StatusTransitionDefinition`（IsHidden、IsSystemDefined）、`UoM`（IsHidden、IsSystemDefined）、`UoMDimension`（IsHidden、IsSystemDefined）、`UoMFactor`（K0Multiplier、Addend、K1Multiplier、Exponent、IsHidden、IsSystemDefined） |
| WI_MS | `WI_ESScenario`（WorkInstructionDefinitionId）、`WorkInstructionDefinition`（IsCurrent）、`WorkInstructionDefinitionParameter`（Direction、IsReadOnly、ParameterType）、`WorkInstructionTemplate`（IsDefault）、`WorkInstructionTemplateParameter`（Direction、IsReadOnly、ParameterType） |
| WI_OP | `WorkInstructionParameter`（IsReadOnly、Direction、ParameterType）、`WorkInstructionSection`（IsCompleted）、`WorkInstructionStep`（Type、IsCompleted）、`WorkInstructionStepItem`（IsCompleted、InstanceNumber、AcquisitionBehavior） |

</details>

## 已登记实体

下面的行号对应《对照表.xlsx》。Sheet3 标出实体表的列记录，Sheet1 标出有实体全名关联的行。表均在 `dbo` 下。

| 功能块 | SDK 实体 | 物理表 | 依据 |
| --- | --- | --- | --- |
| ALG_MS | CleaningCondition | CleaningCondition_S_477219377 | 结构比对，Sheet3 3471–3490，Sheet4 456, 457 |
| ALG_MS | Rule | Rule_Siemens_Simati_820458181 | 结构比对，Sheet3 16119–16136 |
| ALG_MS | Schedule | Schedule_Siemens_S_1790993127 | 结构比对，Sheet3 17178–17202，Sheet4 2712, 2713 |
| ALG_OP | ApplicationLog | ApplicationLog_Siem_951552328 | Sheet1 140，Sheet3 1384–1407 |
| ALG_OP | ApplicationLogParameters | ApplicationLogParam_392457844 | Sheet1 141，Sheet3 1475–1492 |
| ALG_OP | RuleExecution | RuleExecution_Siem_1167481574 | 结构比对，Sheet3 16137–16160 |
| ATN_MS | AcquisitionCycle | AcquisitionCycle_Si_510088176 | Sheet1 49，Sheet3 537–562 |
| ATN_MS | ActivationHistory | ActivationHistory_Si_48913717 | Sheet1 50，Sheet3 626–645 |
| ATN_MS | AutomationChannel | AutomationChannel__1245206354 | Sheet1 51，Sheet3 1671–1709 |
| ATN_MS | AutomationNodeInstance | AutomationNodeInst_1936729108 | Sheet1 52，Sheet3 1895–1921 |
| ATN_MS | AutomationNodeInstanceParameter | AutomationNodeInst_1467553229 | Sheet1 53，Sheet3 1836–1862 |
| ATN_MS | AutomationNodeType | AutomationNodeType__836042976 | Sheet1 54，Sheet3 1970–1993 |
| ATN_MS | AutomationNodeTypeParameter | AutomationNodeType_1499804581 | Sheet1 55，Sheet3 2010–2035 |
| ATN_MS | VersionHistory | VersionHistory_Sie_1410394548 | Sheet1 56，Sheet3 19838–19853 |
| ATN_OP | AutomationNode | AutomationNode_Sieme_81423879 | Sheet1 142，Sheet3 1757–1774 |
| BPF_MS | ProcessContextDefinition | ProcessContextDefin_744805288 | Sheet1 58，Sheet3 14575–14591 |
| BPF_MS | ProcessContextDefinitionUserField | ProcessContextDefini_97885851 | Sheet1 60，Sheet3 14624–14641 |
| BPF_MS | ProcessDefinition | ProcessDefinition__1680138349 | Sheet1 61，Sheet3 14642–14663 |
| BPF_MS | ProcessDefinitionParameter | ProcessDefinitionP_2065629592 | Sheet1 62，Sheet3 14776–14796 |
| BPF_MS | ProcessTemplate | ProcessTemplate_Sie_808422097 | Sheet1 63，Sheet3 15050–15067 |
| BPF_MS | ProcessTemplateParameter | ProcessTemplatePar_1449413655 | 结构比对，Sheet3 15115–15135，Sheet4 2386, 2387 |
| BPF_OP | WorkProcess | WorkProcess_Siemen_1784161351 | Sheet1 143，Sheet3 22335–22358 |
| BPF_OP | WorkProcessContext | WorkProcessContext_1676070624 | Sheet1 144，Sheet3 22374–22390 |
| BPF_OP | WorkProcessContextUserField | WorkProcessContextU_899726672 | Sheet1 145，Sheet3 22470–22487 |
| BPF_OP | WorkProcessElement | WorkProcessElement__629441486 | Sheet1 146，Sheet3 22488–22515 |
| BPF_OP | WorkProcessFlowElementToken | WorkProcessFlowElem_253172817 | Sheet1 148，Sheet3 22696–22725 |
| BPF_OP | WorkProcessLink | WorkProcessLink_Si_1820059210 | Sheet1 149，Sheet3 22742–22761 |
| BPF_OP | WorkProcessModel | WorkProcessModel_S_2133967606 | Sheet1 150，Sheet3 22809–22825 |
| BPF_OP | WorkProcessSequenceFlowToken | WorkProcessSequenc_1315172692 | Sheet1 151，Sheet3 22873–22895 |
| BPF_OP | WorkProcessVariable | WorkProcessVariable_519271362 | Sheet1 152，Sheet3 22975–22998 |
| BRC_MS | BarcodeItemType | BarcodeItemType_Si_1766152608 | 结构比对，Sheet3 2177–2193 |
| BRC_MS | BarcodeRule | BarcodeRule_Siemens_799252857 | Sheet1 2，Sheet3 2241–2257 |
| BRC_MS | BarcodeRulePart | BarcodeRulePart_Siem_78707491 | 结构比对，Sheet3 2289–2311，Sheet4 262, 263 |
| BRC_OP | BarcodeHistory | BarcodeHistory_Sie_1415046724 | 结构比对，Sheet3 2114–2129 |
| BRC_OP | ValidationCheckHistory | ValidationCheckHis_1382938194 | 结构比对，Sheet3 19787–19805，Sheet4 3122, 3123 |
| CHR_MS | BillOfQuality | BillOfQuality_Siem_1380951739 | Sheet1 66，Sheet3 2616–2634 |
| CHR_MS | BoQInspectionOperationLink | BoQInspectionOperat_761254712 | Sheet1 67，Sheet3 2729–2746 |
| CHR_MS | CharacteristicFailureAssociation | CharacteristicFail_1153618594 | 结构比对，Sheet3 2900–2917，Sheet4 360, 361 |
| CHR_MS | CharacteristicRepresentationFrequency | CharacteristicRepre_574157976 | Sheet1 70，Sheet3 3264–3279 |
| CHR_MS | CharacteristicRepresentationReferencedEquipment | CharacteristicRepre_413538556 | Sheet1 71，Sheet3 3201–3216 |
| CHR_MS | CharacteristicRepresentationReferencedMaterial | CharacteristicRepre_577078516 | Sheet1 72，Sheet3 3280–3304 |
| CHR_MS | CharacteristicRepresentation_ESScenario | CharacteristicRepr_1726957173 | 结构比对，Sheet3 3107–3122，[复核来源](OP模型对照.md#本次复核来源) |
| CHR_MS | CharacteristicSpecification | CharacteristicSpeci_112675600 | 继承共表，Sheet3 3389–3423，[复核来源](OP模型对照.md#本次复核来源) |
| CHR_MS | Criticality | Criticality_Siemens_700643663 | Sheet1 74，Sheet3 4299–4315 |
| CHR_MS | FailureReference | FailureReference_Si_891881769 | 结构比对，Sheet3 6780–6796，[复核来源](OP模型对照.md#本次复核来源) |
| CHR_MS | InspectionOperation | InspectionOperation_547376314 | Sheet1 75，Sheet3 8217–8235 |
| CHR_MS | InspectionOperationProcessDefintionLink | InspectionOperationP_81599221 | 结构比对，Sheet3 8236–8252，Sheet4 1262, 1263 |
| CHR_OP | CandidateSerial | CandidateSerial_Si_1322327770 | 结构比对，Sheet3 2759–2773，[复核来源](OP模型对照.md#本次复核来源) |
| CHR_OP | InspectionAcquisitionContext | InspectionAcquisiti_557646680 | 结构比对，Sheet3 7869–7886，[复核来源](OP模型对照.md#本次复核来源) |
| CHR_OP | InspectionExecutionEngine | InspectionExecutio_1268541852 | 结构比对，Sheet3 8016–8043，[复核来源](OP模型对照.md#本次复核来源) |
| CHR_OP | InspectionOrder | InspectionOrder_Si_2142042601 | 结构比对，Sheet3 8253–8274 |
| CHR_OP | InspectionOrderOperation | InspectionOrderOpe_1945494355 | 结构比对，Sheet3 8353–8377，Sheet4 1280, 1281 |
| CHR_OP | InspectionOrderOperationWorkProcess | InspectionOrderOper_393142955 | 结构比对，Sheet3 8378–8398 |
| CHR_OP | InspectionSample | InspectionSample_S_1984849077 | 结构比对，Sheet3 8531–8556，Sheet4 1308, 1309 |
| CHR_OP | InspectionValue | InspectionValue_Siem_97476695 | 结构比对，Sheet3 8605–8627，Sheet4 1320, 1321 |
| CHR_OP | PartBasedChrReprContainer | PartBasedChrReprCon_649761839 | 结构比对，Sheet3 13615–13628，[复核来源](OP模型对照.md#本次复核来源) |
| CHR_OP | PartBasedInspectionExecutionCriteria | PartBasedInspectio_1576723625 | Sheet1 154，Sheet3 13676–13691 |
| CHR_OP | RuntimeCharacteristicRepresentation | RuntimeCharacteris_1195087565 | 结构比对，Sheet3 16286–16321，Sheet4 2570, 2571 |
| CHR_OP | RuntimeCharacteristicRepresentationContainer | RuntimeCharacteristi_58800709 | 结构比对，Sheet3 16450–16463，[复核来源](OP模型对照.md#本次复核来源) |
| CHR_OP | TimeBasedInspectionExecutionEngine | TimeBasedInspection_505718701 | 结构比对，Sheet3 19456–19490，[复核来源](OP模型对照.md#本次复核来源) |
| CHR_OP | VisualDetectedFailure | VisualDetectedFailu_686437194 | 结构比对，Sheet3 19932–19954，Sheet4 3148, 3149 |
| CT_MS | ControlSystemStatusMapping | ControlSystemStatu_1023436242 | Sheet1 252，Sheet3 4025–4045 |
| CT_OP | ControlTaskNotification | ControlTaskNotifica_489218556 | 结构比对，Sheet3 4124–4142，Sheet4 566, 567 |
| Configuration_RF | ConfigurationAppDomain | ConfigurationAppDom_384729938 | Sheet1 43，Sheet3 3645–3661 |
| Configuration_RF | ConfigurationKey | ConfigurationKey_S_1328015939 | Sheet1 45，Sheet3 3757–3780 |
| Configuration_RF | ConfigurationKeyMultiValue | ConfigurationKeyMu_1193826578 | Sheet1 47，Sheet3 3812–3832 |
| DEF_MS | Attachment | Attachment_Siemens__264466462 | 结构比对，Sheet3 1541–1558，[复核来源](OP模型对照.md#本次复核来源) |
| DEF_MS | DCDQualityAction | QualityAction_Sieme_826740324 | Sheet1 4，Sheet3 15622–15640 |
| DEF_MS | Failure | Failure_Siemens_Op_1949421172 | Sheet1 5，Sheet3 6537–6555 |
| DEF_MS | FailureChild | FailureChild_Sieme_1815082456 | 结构比对，Sheet3 6556–6572，Sheet4 972, 973 |
| DEF_MS | FailureParent | FailureParent_Siem_1194345608 | 结构比对，Sheet3 6716–6732，Sheet4 1004, 1005 |
| DEF_MS | QualityAction | QualityAction_Sieme_826740324 | 继承共表，Sheet3 15622–15640，[复核来源](OP模型对照.md#本次复核来源) |
| DEF_MS | QualitySubAction | QualitySubAction_Si_970669077 | Sheet1 7，Sheet3 15688–15708 |
| DOC_MS | Category | Category_Siemens_Op_278606897 | 结构比对，Sheet3 2837–2852，Sheet4 348, 349 |
| DOC_MS | Document | Document_Siemens_O_1694986282 | Sheet1 8，Sheet3 4428–4454 |
| DOC_MS | DocumentCategory | DocumentCategory_Sie_90900765 | 结构比对，Sheet3 4455–4470 |
| DOC_MS | DocumentEntityLink | DocumentEntityLink_1775644455 | Sheet1 9，Sheet3 4518–4534 |
| EQU_MS | EquipmentConfiguration | EquipmentConfigura_2026297865 | Sheet1 77，Sheet3 4743–4760 |
| EQU_MS | EquipmentConfigurationProperty | EquipmentConfigurat_249080114 | Sheet1 78，Sheet3 4808–4826 |
| EQU_MS | EquipmentConfigurationPropertyAttribute | EquipmentConfigurat_357063114 | Sheet1 79，Sheet3 4827–4845 |
| EQU_MS | EquipmentConfigurationStateMachine | EquipmentConfigura_1508969645 | Sheet1 80，Sheet3 4650–4665 |
| EQU_MS | EquipmentGraphConfiguration | EquipmentGraphConfi_992118705 | Sheet1 81，Sheet3 5103–5121 |
| EQU_MS | EquipmentGraphLinkConfiguration | EquipmentGraphLinkC_636721155 | Sheet1 82，Sheet3 5221–5240 |
| EQU_MS | EquipmentGraphNodeConfiguration | EquipmentGraphNodeC_964944686 | Sheet1 83，Sheet3 5371–5389 |
| EQU_MS | EquipmentGraphType | EquipmentGraphType_1953376525 | Sheet1 85，Sheet3 5406–5421 |
| EQU_MS | EquipmentGroupConfiguration | EquipmentGroupConf_1348866725 | Sheet1 86，Sheet3 5502–5518 |
| EQU_MS | EquipmentLevel | EquipmentLevel_Sie_1829947488 | Sheet1 88，Sheet3 5630–5647 |
| EQU_MS | EquipmentType | EquipmentType_Siemen_12677547 | Sheet1 90，Sheet3 6176–6193 |
| EQU_MS | EquipmentTypeProperty | EquipmentTypeProper_251537292 | Sheet1 92，Sheet3 6322–6340 |
| EQU_MS | EquipmentTypePropertyAttribute | EquipmentTypePrope_1607259999 | Sheet1 94，Sheet3 6257–6275 |
| EQU_MS | EquipmentTypeStateMachine | EquipmentTypeStateM_117284564 | Sheet1 95，Sheet3 6373–6388 |
| EQU_OP | Equipment | Equipment_Siemens__2037264456 | Sheet1 156，Sheet3 4629–4649 |
| EQU_OP | EquipmentGraphLink | EquipmentGraphLink_2139309559 | Sheet1 157，Sheet3 5200–5220 |
| EQU_OP | EquipmentGraphNode | EquipmentGraphNode__200408322 | Sheet1 158，Sheet3 5257–5276 |
| EQU_OP | EquipmentGroup | EquipmentGroup_Sie_1867483323 | Sheet1 159，Sheet3 5453–5470 |
| EQU_OP | EquipmentProperty | EquipmentProperty__1827472024 | Sheet1 160，Sheet3 5901–5919 |
| EQU_OP | EquipmentPropertyAttribute | EquipmentPropertyA_2086649812 | Sheet1 161，Sheet3 5952–5970 |
| EQU_OP | EquipmentStateMachine | EquipmentStateMachi_443044294 | Sheet1 162，Sheet3 6080–6096 |
| ES_MS | ScenarioConfiguration | ScenarioConfiguratio_62915315 | Sheet1 96，Sheet3 17116–17136 |
| ES_MS | SignatureConfiguration | SignatureConfigurat_617861587 | Sheet1 97，Sheet3 17610–17632 |
| HNS_MS | ConfigurationEntityLink | ConfigurationEntit_1996524913 | 结构比对，Sheet3 3709–3725 |
| HNS_MS | HazardAndSafetyConfiguration | HazardAndSafetyConf_445266666 | Sheet1 11，Sheet3 7496–7513 |
| HNS_MS | HazardAndSafetyPictogram | HazardAndSafetyPic_2013230192 | Sheet1 12，Sheet3 7593–7610 |
| HNS_MS | HazardAndSafetyPictogramsOfConfiguration | HazardAndSafetyPict_620956335 | Sheet1 13，Sheet3 7626–7643 |
| HNS_MS | HazardAndSafetyStatement | HazardAndSafetyStat_453369276 | 结构比对，Sheet3 7756–7771 |
| HNS_MS | HazardAndSafetyStatementsOfConfiguration | HazardAndSafetyStat_135116255 | 结构比对，Sheet3 7738–7755，Sheet4 1182, 1183, 1184, 1185 |
| IN_MSG_OP | MsgQueue | MsgQueue_Siemens_O_1209500407 | 结构比对，Sheet3 11402–11419 |
| IN_MSG_OP | MsgQueueDictionary | MsgQueueDictionary__475594118 | 结构比对，Sheet3 11420–11436，Sheet4 1770, 1771 |
| IN_MSG_OP | OutMsgQueue | OutMsgQueue_Siemens_177235352 | 结构比对，Sheet3 13371–13388 |
| LBM_MS | LabelPrinter | LabelPrinter_Sieme_2074202076 | Sheet1 98，Sheet3 9052–9069 |
| LBM_MS | LabelTag | LabelTag_Siemens_S_1896160081 | Sheet1 99，Sheet3 9285–9304 |
| LBM_MS | LabelTemplate | LabelTemplate_Siem_1509653374 | Sheet1 100，Sheet3 9352–9378 |
| LBM_MS | LabelType | LabelType_Siemens_S_242164393 | Sheet1 101，Sheet3 9426–9441 |
| LBM_OP | LabelPrintHistory | LabelPrintHistory_S_743991775 | Sheet1 163，Sheet3 9149–9189 |
| LBM_OP | LabelPrintHistoryTag | LabelPrintHistoryTa_877143945 | Sheet1 164，Sheet3 9252–9268 |
| MAT_MS | Material | Material_Siemens_Si_170253665 | Sheet1 102，Sheet3 9854–9875 |
| MAT_MS | MaterialGroup | MaterialGroup_Siem_2035655829 | Sheet1 103，Sheet3 9980–9995 |
| MAT_MS | MaterialProperty | MaterialProperty_S_1277555573 | Sheet1 104，Sheet3 10331–10349 |
| MAT_MS | MaterialTemplate | MaterialTemplate_Si_324870838 | Sheet1 106，Sheet3 10602–10619 |
| MAT_MS | MaterialTemplateProperty | MaterialTemplatePr_1803757793 | Sheet1 108，Sheet3 10667–10685 |
| MAT_OP | MaterialLot | MaterialLot_Siemen_1503124121 | Sheet1 165，Sheet3 10059–10082 |
| MAT_OP | MaterialLotProperty | MaterialLotPropert_2085247210 | Sheet1 166，Sheet3 10133–10151 |
| MAT_OP | MaterialLotTemplate | MaterialLotTemplat_1058786999 | Sheet1 167，Sheet3 10184–10201 |
| MAT_OP | MaterialLotTemplateProperty | MaterialLotTemplate_547805931 | Sheet1 168，Sheet3 10280–10298 |
| MAT_OP | MaterialTrackingUnit | MaterialTrackingUni_494706508 | Sheet1 169，Sheet3 11141–11172 |
| MAT_OP | MaterialTrackingUnitAggregate | MaterialTrackingUni_501508027 | Sheet1 170，Sheet3 11173–11202 |
| MAT_OP | MaterialTrackingUnitAggregateProperty | MaterialTrackingUn_1438492492 | Sheet1 171，Sheet3 10862–10880 |
| MAT_OP | MaterialTrackingUnitAggregateTemplate | MaterialTrackingUni_993060729 | Sheet1 173，Sheet3 11267–11284 |
| MAT_OP | MaterialTrackingUnitAggregateTemplateProperty | MaterialTrackingUn_1196636240 | Sheet1 175，Sheet3 10797–10815 |
| MAT_OP | MaterialTrackingUnitProperty | MaterialTrackingUn_1899383600 | Sheet1 176，Sheet3 11012–11030 |
| MAT_OP | MaterialTrackingUnitTemplate | MaterialTrackingUn_1840155486 | Sheet1 177，Sheet3 10994–11011 |
| MAT_OP | MaterialTrackingUnitTemplateProperty | MaterialTrackingUn_1583982630 | Sheet1 179，Sheet3 10928–10946 |
| OPCUAConnect_MS | EquipmentConfigurationToAutomationNodeInstance | EquipmentConfigura_2122470422 | Sheet1 109，Sheet3 4761–4776 |
| OPCUAConnect_MS | EquipmentTypeToAutomationNodeType | EquipmentTypeToAut_1351128142 | 结构比对，Sheet3 6435–6450，Sheet4 952, 953 |
| OPCUAConnect_OP | EquipmentToAutomationNode | EquipmentToAutomat_1935242997 | Sheet1 180，Sheet3 6113–6128 |
| PICore_MS | OperationEquipmentSpecification | OperationEquipmentS_348945849 | Sheet1 254，Sheet3 12400–12420 |
| PICore_MS | OperationMaterialSpecification | OperationMaterialS_1527521490 | Sheet1 255，Sheet3 12530–12560 |
| PICore_MS | OperationMaterialSpecificationDirection | OperationMaterialS_1724520051 | Sheet1 257，Sheet3 12561–12576 |
| PICore_MS | OperationMaterialSpecificationUsage | OperationMaterialS_1840065191 | 结构比对，Sheet3 12577–12592 |
| PICore_MS | OperationParameterSpecification | OperationParameterS_930477667 | Sheet1 258，Sheet3 12777–12810 |
| PICore_MS | OperationToProcessDefinition | OperationToProcess_1829946536 | Sheet1 259，Sheet3 12827–12844 |
| PICore_MS | ParametersCatalogue | ParametersCatalogue_679212484 | Sheet1 260，Sheet3 13556–13583 |
| PICore_MS | ProcessDefinitionEntityAssociation | ProcessDefinitionE_1531735974 | 结构比对，Sheet3 14680–14697 |
| PICore_MS | StorageHierarchy | StorageHierarchy_Si_965302140 | 结构比对，Sheet3 18643–18659 |
| PICore_MS | WorkMaster | WorkMaster_Siemens_1174780169 | Sheet1 261，Sheet3 20946–20971 |
| PICore_MS | WorkMasterHeaderParameter | WorkMasterHeaderPa_1578763129 | Sheet1 262，Sheet3 21019–21048 |
| PICore_MS | WorkMasterOperation | WorkMasterOperatio_1511147805 | Sheet1 263，Sheet3 21113–21141 |
| PICore_MS | WorkMasterOperationToProcessDefinition | WorkMasterOperation_346406093 | Sheet1 264，Sheet3 21158–21176 |
| PICore_MS | WorkMasterToInspectionMasterPlan | WorkMasterToInspec_1101656130 | Sheet1 265，Sheet3 21224–21240 |
| PICore_OP | ActualMaterialMTU | ActualMaterialMTU__1871174980 | Sheet1 274，Sheet3 677–697 |
| PICore_OP | InspectionOrderToWorkOrder | InspectionOrderToWo_158989701 | 结构比对，Sheet3 8484–8499，Sheet4 1300, 1301 |
| PICore_OP | MaterialRequirementMTU | MaterialRequiremen_2042899922 | Sheet1 275，Sheet3 10480–10500 |
| PICore_OP | WorkOrderHeaderParameter | WorkOrderHeaderPar_1415093556 | Sheet1 278，Sheet3 21455–21481 |
| PICore_OP | WorkOrderOperationActualEquipment | WorkOrderOperation_1945809747 | 结构比对，Sheet3 21817–21837，Sheet4 3446, 3447 |
| PICore_OP | WorkOrderOperationActualMaterial | WorkOrderOperation_1724462461 | Sheet1 280，Sheet3 21772–21800 |
| PICore_OP | WorkOrderOperationEquipmentRequirement | WorkOrderOperationEq_36425342 | Sheet1 281，Sheet3 21937–21959 |
| PICore_OP | WorkOrderOperationInspectionRequirement | WorkOrderOperationI_705622714 | 结构比对，Sheet3 21976–21992，Sheet4 3472, 3473 |
| PICore_OP | WorkOrderOperationParameterSpecification | WorkOrderOperation_1075185191 | Sheet1 284，Sheet3 21537–21570 |
| PICore_OP | WorkOrderOperationWorkProcess | WorkOrderOperation_1504451725 | Sheet1 285，Sheet3 21694–21712 |
| PIEquipment_MS | PIEquipment_MaterialBehaviorType | MaterialBehaviorTy_1366853636 | Sheet1 268，Sheet3 9876–9891 |
| PIInterop_OP | InteroperabilityData | InteroperabilityDa_1288211372 | Sheet1 288，Sheet3 8707–8752 |
| PIInterop_OP | InteroperabilityDataProperty | InteroperabilityDat_867962300 | Sheet1 289，Sheet3 8815–8833 |
| PIMaterial_MS | PIMaterial_MaterialPropertyAttribute | MaterialPropertyAtt_706115540 | Sheet1 270，Sheet3 10397–10414 |
| PIOrder_OP | Order | Order_Siemens_Simati_69827994 | Sheet1 291，Sheet3 12957–12984 |
| PIOrder_OP | OrderOperationEquipmentRequirement | OrderOperationEqui_1003603520 | 结构比对，Sheet3 13038–13056，Sheet4 2048, 2049 |
| PIOrder_OP | OrderOperationMaterialRequirement | OrderOperationMater_417492286 | Sheet1 293，Sheet3 13167–13190 |
| PIOrder_OP | OrderOperationParameterRequirement | OrderOperationPara_1075375672 | Sheet1 294，Sheet3 13206–13226 |
| PIOrder_OP | OrderUserField | OrderUserField_Sie_1568720380 | Sheet1 296，Sheet3 13306–13323 |
| PITnT_OP | EquipmentOperationTracking | EquipmentOperation_1454680689 | Sheet1 297，Sheet3 5746–5772 |
| PITnT_OP | EquipmentOperationTrackingProperty | EquipmentOperation_1224731610 | Sheet1 298，Sheet3 5727–5745 |
| PITnT_OP | EquipmentOperationTrackingPropertyAttribute | EquipmentOperationT_144648749 | Sheet1 299，Sheet3 5834–5852 |
| PITnT_OP | MTUOperationMaterial | MTUOperationMateri_1953736380 | Sheet1 300，Sheet3 11578–11593 |
| PITnT_OP | MTUOperationTracking | MTUOperationTracki_1251369089 | Sheet1 301，Sheet3 11641–11684 |
| PITnT_OP | MTUOperationTrackingProperty | MTUOperationTracki_1982325539 | Sheet1 302，Sheet3 11701–11719 |
| PITnT_OP | MTUOperationType | MTUOperationType_S_1999203700 | Sheet1 304，Sheet3 11751–11766 |
| PITnT_OP | MTUTrackingInconsistency | MTUTrackingInconsi_1851357508 | 结构比对，Sheet3 11830–11846，Sheet4 1844, 1845 |
| PRM_MS | Person | Person_Siemens_Sima_950534528 | Sheet1 110，Sheet3 13708–13744 |
| PRM_MS | PersonGroup | PersonGroup_Siemens_852389223 | Sheet1 111，Sheet3 13776–13791 |
| PRM_MS | PersonGroupSegregationTag | PersonGroupSegregat_119842726 | Sheet1 112，Sheet3 13854–13869 |
| PRM_MS | PersonSegregationTag | PersonSegregationT_1290519145 | Sheet1 113，Sheet3 13902–13917 |
| ProductionContext_RF | ProductionContext | ProductionContext_S_878207694 | Sheet1 305，Sheet3 15270–15287 |
| ProductionContext_RF | ProductionContextField | ProductionContextFi_929441558 | Sheet1 306，Sheet3 15366–15382 |
| ProductionHistory_MS | ContextAliasAssociationWithEntity | ContextAliasAssociat_92590254 | Sheet1 16，Sheet3 3943–3958 |
| ProductionHistory_OP | ContextFields | ContextFields_Siem_1337469273 | Sheet1 21，Sheet3 3959–3977 |
| ProductionHistory_OP | ProductionHistoryRecord | ProductionHistoryR_1247477467 | Sheet1 22，Sheet3 15383–15409 |
| ProductionHistory_OP | ProductionHistoryRecordUpdateDetails | ProductionHistoryR_2066796202 | Sheet1 23，Sheet3 15426–15445 |
| Read_Chn | FormulaCategoryInfo | FormulaCategoryInfo_231784524 | 结构比对，Sheet3 7304–7318，[复核来源](OP模型对照.md#本次复核来源) |
| Read_Chn | FormulaInfo | FormulaInfo_Siemens_155547875 | 结构比对，Sheet3 7335–7354，[复核来源](OP模型对照.md#本次复核来源) |
| Read_Chn | MasterRecipeInfo | MasterRecipeInfo_Si_974395258 | 结构比对，Sheet3 9788–9805，[复核来源](OP模型对照.md#本次复核来源) |
| SGN_MS | HostSignalRuleRuntimeStatus | HostSignalRuleRunt_1744676118 | Sheet1 114，Sheet3 7804–7822 |
| SGN_MS | SignalRule | SignalRule_Siemens_1801878985 | Sheet1 115，Sheet3 17326–17356 |
| SGN_MS | SignalRuleConfiguration | SignalRuleConfigur_1136630605 | Sheet1 116，Sheet3 17357–17374 |
| SGN_MS | SignalRuleTemplate | SignalRuleTemplate__142328303 | Sheet1 118，Sheet3 17499–17515 |
| Sampling_OP | Sample | Sample_Siemens_Opce_108366506 | 结构比对，Sheet3 16577–16620 |
| Sampling_OP | SampleResult | SampleResult_Sieme_2054851575 | 结构比对，Sheet3 16788–16805，Sheet4 2652, 2653 |
| Scale_MS | Scale_ScaleRangeConfiguration | ScaleRangeConfigura_263711482 | Sheet1 27，Sheet3 16972–16989 |
| Scale_OP | Scale_ScaleRange | ScaleRange_Siemens__147131923 | Sheet1 38，Sheet3 16938–16956 |
| StepFlow_MS | StepDefinition | StepDefinition_Sie_1141358142 | Sheet1 28，Sheet3 18132–18155 |
| StepFlow_MS | StepDefinitionTransition | StepDefinitionTran_1001639164 | Sheet1 29，Sheet3 18203–18223 |
| StepFlow_MS | StepFlowDefinition | StepFlowDefinition_1453777630 | Sheet1 30，Sheet3 18335–18351 |
| StepFlow_MS | StepTemplate | StepTemplate_Sieme_1526690080 | Sheet1 32，Sheet3 18430–18448 |
| StepFlow_MS | StepTemplateTransition | StepTemplateTransi_1286672203 | Sheet1 34，Sheet3 18496–18513 |
| StepFlow_OP | Step | Step_Siemens_Opcent_112561095 | Sheet1 39，Sheet3 18109–18131 |
| StepFlow_OP | StepFlow | StepFlow_Siemens_Opc_86902744 | Sheet1 40，Sheet3 18302–18318 |
| StepFlow_OP | StepTransition | StepTransition_Sie_1756881917 | Sheet1 41，Sheet3 18577–18595 |
| TSK_MS | TaskContextDefinition | TaskContextDefinit_1640870777 | Sheet1 120，Sheet3 18777–18793 |
| TSK_MS | TaskContextDefinitionUserField | TaskContextDefiniti_958191086 | Sheet1 122，Sheet3 18858–18875 |
| TSK_MS | TaskDefinition | TaskDefinition_Sieme_81158749 | Sheet1 124，Sheet3 19018–19043 |
| TSK_MS | TaskDefinitionParameter | TaskDefinitionParam_745321786 | Sheet1 126，Sheet3 19138–19158 |
| TSK_MS | TaskType | TaskType_Siemens_S_1938738239 | Sheet1 128，Sheet3 19351–19372 |
| TSK_OP | Task | Task_Siemens_Simati_357457326 | Sheet1 181，Sheet3 18723–18756 |
| TSK_OP | TaskContext | TaskContext_Siemens_395418495 | Sheet1 182，Sheet3 18757–18776 |
| TSK_OP | TaskContextUserField | TaskContextUserFie_1378904516 | Sheet1 183，Sheet3 18953–18970 |
| TSK_OP | TaskParameter | TaskParameter_Sieme_400426804 | Sheet1 184，Sheet3 19255–19275 |
| TSK_OP | WorkflowGateway | WorkflowGateway_Siem_11748377 | Sheet1 185，Sheet3 20168–20184 |
| UDM_MS | BillOfMaterials | BillOfMaterials_Si_1599946022 | Sheet1 129，Sheet3 2400–2421 |
| UDM_MS | BillOfMaterialsItem | BillOfMaterialsItem_740980688 | Sheet1 130，Sheet3 2505–2534 |
| UDM_MS | BillOfMaterialsTemplate | MasterDataTemplate_1180080737 | Sheet1 131，Sheet3 9709–9725 |
| UDM_MS | BillOfMaterialsUserField | BillOfMaterialsUser_530003866 | Sheet1 132，Sheet3 2598–2615 |
| UDM_MS | MasterDataTemplate | MasterDataTemplate_1180080737 | 继承共表，Sheet3 9709–9725，[复核来源](OP模型对照.md#本次复核来源) |
| UDM_MS | MasterDataTemplateUserField | MasterDataTemplate_1127642263 | Sheet1 133，Sheet3 9675–9692 |
| UDM_MS | Operation | Operation_Siemens__1738138217 | Sheet1 135，Sheet3 12202–12222 |
| UDM_MS | OperationUserField | OperationUserField_1786799055 | Sheet1 136，Sheet3 12924–12941 |
| UDM_OP | OperationalDataTemplate | OperationalDataTem_1840320327 | 继承共表，Sheet3 12254–12271，[复核来源](OP模型对照.md#本次复核来源) |
| UDM_OP | OperationalDataTemplateUserField | OperationalDataTem_2012634328 | Sheet1 186，Sheet3 12287–12304 |
| UDM_OP | WorkOrder | WorkOrder_Siemens_S_552758459 | Sheet1 188，Sheet3 21304–21330 |
| UDM_OP | WorkOrderContext | WorkOrderContext_S_1406918012 | Sheet1 189，Sheet3 21331–21347 |
| UDM_OP | WorkOrderOperation | WorkOrderOperation__171792286 | Sheet1 190，Sheet3 21513–21536 |
| UDM_OP | WorkOrderOperationMaterialRequirement | WorkOrderOperation_2072960688 | Sheet1 191，Sheet3 21854–21874 |
| UDM_OP | WorkOrderOperationUserField | WorkOrderOperationUs_34178630 | 结构比对，Sheet3 22104–22121，Sheet4 3496, 3497 |
| UDM_OP | WorkOrderTemplate | OperationalDataTem_1840320327 | Sheet1 192，Sheet3 12254–12271 |
| UDM_OP | WorkOrderUserField | WorkOrderUserField__677382887 | Sheet1 193，Sheet3 22270–22287 |
| UDM_RF | Counter | Counter_Siemens_Si_1221226412 | Sheet1 202，Sheet3 4224–4246 |
| UDM_RF | CustomPart | CustomPart_Siemens__826787275 | 结构比对，Sheet3 4363–4380 |
| UDM_RF | NumberingPattern | NumberingPattern_Si_787526314 | Sheet1 204，Sheet3 11878–11895 |
| UDM_RF | NumberingPatternEntity | NumberingPatternEn_1068548328 | Sheet1 206，Sheet3 11896–11909 |
| UDM_RF | NumberingPatternEntityInfo | NumberingPatternEn_1414843593 | Sheet1 208，Sheet3 11941–11958 |
| UDM_RF | NumberingPatternParameter | NumberingPatternPa_1271659276 | Sheet1 210，Sheet3 12084–12099 |
| UDM_RF | NumberingPatternPart | NumberingPatternPar_971705477 | Sheet1 212，Sheet3 12163–12185 |
| UDM_RF | PrefilledRegularExpression | PrefilledRegularEx_2079796100 | Sheet1 214，Sheet3 14498–14512 |
| UDM_RF | StateMachine | StateMachine_Sieme_1041717748 | Sheet1 216，Sheet3 17697–17714 |
| UDM_RF | Status | Status_Siemens_Sim_2045546455 | Sheet1 218，Sheet3 17762–17784 |
| UDM_RF | StatusBehaviorDefinition | StatusBehaviorDefi_1505517750 | Sheet1 220，Sheet3 17817–17832 |
| UDM_RF | StatusDefinition | StatusDefinition_S_1570320917 | Sheet1 222，Sheet3 17864–17883 |
| UDM_RF | StatusTransition | StatusTransition_S_1553768029 | Sheet1 224，Sheet3 17978–17998 |
| UDM_RF | StatusTransitionDefinition | StatusTransitionDe_1804470625 | Sheet1 226，Sheet3 18015–18030 |
| UDM_RF | UoM | UoM_Siemens_Simati_1027974907 | Sheet1 228，Sheet3 19532–19553 |
| UDM_RF | UoMDimension | UoMDimension_Siemen_723335141 | Sheet1 230，Sheet3 19554–19571 |
| UDM_RF | UoMFactor | UoMFactor_Siemens__1410949202 | Sheet1 232，Sheet3 19650–19672 |
| WI_MS | WI_ESScenario | WI_ESScenario_Siem_1000630785 | Sheet1 137，Sheet3 20040–20057 |
| WI_MS | WorkInstructionDefinition | WorkInstructionDefi_275522137 | Sheet1 138，Sheet3 20337–20358 |
| WI_MS | WorkInstructionDefinitionParameter | WorkInstructionDef_1524179104 | Sheet1 139，Sheet3 20300–20320 |
| WI_MS | WorkInstructionTemplate | WorkInstructionTemp_226587936 | 结构比对，Sheet3 20860–20877 |
| WI_MS | WorkInstructionTemplateParameter | WorkInstructionTemp_728948989 | 结构比对，Sheet3 20893–20913，Sheet4 3300, 3301 |
| WI_OP | WorkInstruction | WorkInstruction_Si_1625357712 | Sheet1 194，Sheet3 20232–20253 |
| WI_OP | WorkInstructionParameter | WorkInstructionPara_177782920 | Sheet1 195，Sheet3 20469–20489 |
| WI_OP | WorkInstructionSection | WorkInstructionSect_440022636 | Sheet1 196，Sheet3 20537–20556 |
| WI_OP | WorkInstructionStep | WorkInstructionStep_378352642 | Sheet1 197，Sheet3 20698–20726 |
| WI_OP | WorkInstructionStepItem | WorkInstructionStepIt_1299831 | Sheet1 198，Sheet3 20758–20796 |
| WI_OP | WorkInstructionStepItemLimit | WorkInstructionStep_626862590 | Sheet1 199，Sheet3 20727–20757 |
| WI_TASK_OP | WITask_WIReference | WIReference_Siemen_1084886858 | Sheet1 200，Sheet3 20105–20120 |

## 本次模型对照补入的映射

**项目事实：** [OP 模型对照](OP模型对照.md#本次复核来源)的 48 项表级确认中，19 项已有 SDK 类型。本次登记 16 项。主数据模板、运行数据模板、质量特性规格和质量措施按基类字段读取已确认的共享表。电子签名场景及批处理抬头是同表值对象。检验采集上下文、特性规格和模板用户字段等已核对的直接导航使用成对的 ID 和逻辑删除外键。

**当前证据限制：** `VariableCharacteristicSpecification`、`VisualCharacteristicSpecification`、`GeneralQualityAction` 的共有表及字段已核对，目标库的派生类型判别值仍待确认。三者的独立 SqlSugar 查询入口暂未登记。

## Facet 表与标准扩展

**项目事实：** 依据 OP2307 功能块参考中各 `DataModel` 的 Facet 定义、《对照表.xlsx》Sheet3 列定义、Sheet4 外键及 EXPR 实际表结构，以下 27 个根实体支持 `Includes(x => x.Facets)`。32 种标准扩展共用各自根实体的扩展表，不计入上表的独立查询入口。所有列出的根实体都支持[现场注册](../README.md#注册现场-facet-扩展)。

[FacetTables.Columns.cs](../Opcenter.Sdk.SqlSugar/Mappings/Facets/FacetTables.Columns.cs) 记录每张表指向根实体的两列，分别对应 `Id` 和 `IsDeleted`。[StandardFacetTypes.cs](../Models/StandardFacetTypes.cs) 维护 OData 和 SqlSugar 共用的标准类型与完整 `EntityType` 对照。[StandardFacets.cs](../Opcenter.Sdk.SqlSugar/Mappings/Facets/StandardFacets.cs) 登记 SQL Server 物理列读取逻辑。标准类型的命名空间为 `Opcenter.Sdk.Librarys.<功能块>.Facets`。

| 根实体 | 扩展表（dbo） | 标准扩展（功能块.类型） |
| --- | --- | --- |
| ActualMaterialMTU | ActualMaterialMTUFa_856721504 | 按现场注册 |
| ApplicationLog | ApplicationLogFacet_820101544 | ApplicationLogExt.ApplicationLogExtension |
| BillOfMaterials | BillOfMaterialsFac_1346149460 | PICore_MS.BillOfMaterialsExtended |
| BillOfMaterialsItem | BillOfMaterialsIte_1111824710 | 按现场注册 |
| Equipment | EquipmentFacet_Siem_712325194 | EquipmentLabeling_OP.EquipLabeling、EquipAllocation_OP.EquipmentAllocationProperties、Scale_OP.ScaleProperties、PIEquipment_OP.MaterialBehavior、PIEquipment_OP.ProcessAdditionalProperties |
| EquipmentConfiguration | EquipmentConfigurat_705532013 | EquipmentLabeling_MS.EquipConfigLabeling、EquipAllocation_MS.EquipmentAllocationPropertiesConfiguration、Scale_MS.ScaleConfigurationProperties、PIEquipment_MS.MaterialBehaviorConfiguration、PIEquipment_MS.ProcessAdditionalPropertiesConfiguration |
| FormulaInfo | FormulaInfoFacet_S_1654345263 | Read_Chn.FormulaParameterInfo |
| InspectionOrderOperation | InspectionOrderOper_943803250 | Sampling_OP.RecurringTimer |
| InspectionSample | InspectionSampleFa_1591458715 | Sampling_OP.InspectionSampleWithEXPRSample |
| MasterRecipeInfo | MasterRecipeInfoFa_1809196833 | Read_Chn.MasterRecipeParameterInfo |
| Material | MaterialFacet_Siem_2004883028 | MaterialLabeling_MS.MaterialLabeling、PIMaterial_MS.ProcessAdditionalProperties |
| MaterialLot | MaterialLotFacet_S_1543842550 | PIMaterial_OP.MaterialLotProcessAdditionalProperties |
| MaterialProperty | MaterialPropertyFac_210832078 | PIMaterial_MS.MaterialPropertyExt |
| MaterialTrackingUnitAggregate | MaterialTrackingUnit_70954699 | MaterialLabeling_OP.MaterialTrackingUnitAggregateLabeling |
| MaterialTrackingUnitAggregateTemplate | MaterialTrackingUnit_50004390 | MaterialLabeling_OP.MaterialTrackingUnitAggregateTemplateLabeling |
| OperationMaterialSpecification | OperationMaterialSp_703383387 | 按现场注册 |
| OperationParameterSpecification | OperationParameter_2018126084 | PICore_MS.ProcessDefinitionParametersMapping |
| OutMsgQueue | OutMsgQueueFacet_Si_377075913 | OPCUAHandshake_OP.OutMsgQueueExtended |
| Task | TaskFacet_Siemens__1701992305 | SearchTask_OP.SearchTask、EquipAllocation_OP.EquipmentAllocationTask |
| TaskDefinition | TaskDefinitionFace_1176040152 | SearchTask_MS.SearchTaskDefinition、EquipAllocation_MS.EquipmentAllocationTaskDefinition |
| TaskDefinitionParameter | TaskDefinitionParam_702596564 | 按现场注册 |
| TaskParameter | TaskParameterFacet_1677296121 | 按现场注册 |
| WorkMasterOperation | WorkMasterOperatio_1232694174 | 按现场注册 |
| WorkOrder | WorkOrderFacet_Siem_649674359 | PICore_OP.WorkOrderExtended |
| WorkOrderOperation | WorkOrderOperation_1396136903 | PICore_OP.WorkOrderOperationExtended |
| WorkOrderOperationMaterialRequirement | WorkOrderOperation_1711901002 | PICore_OP.WorkOrderOperationMaterialRequirementExtended |
| WorkOrderOperationParameterSpecification | WorkOrderOperationP_667639651 | PICore_OP.WorkProcessParametersMapping |

**当前证据限制：** 未在此列出的预留表不自动生成导航。表中标为“按现场注册”的项已核对复合外键，未内置具体扩展类型。现场新增列或更改列名后需核对注册回调。称量设备的 `ConnectChannelSource` 和 `ConnectChannelSourcePort` 在配置表和运行表中均使用截短列名，按 OP 字段顺序和 EXPR 中来源文本、端口数字的分布对应，缺少原始长列名与短列名的直接对照。

## 已补齐的导航

**项目事实：** 本轮增加 55 条直接外键导航和 23 条关联表导航。直接关系保留 `Id` 和 `IsDeleted` 两个分量。关联表对两端分别核对复合外键。外键依据为《对照表.xlsx》Sheet4。流程元素的 `Outgoing` 和 `Incoming` 分别对应 `FromElement` 和 `ToElement`，追溯物料的 `MTUOperationsSource` 和 `MTUOperationsDestination` 分别对应 `SourceMaterial` 和 `DestinationMaterial`，依据为 OP2307 的 `BPF_OP.OPModel`、`PITnT_OP.OPModel` 关系定义和 Sheet4 第 3598–3601、1812–1815 行。

| 功能块 | 新增导航使用的关联表 | Sheet4 行 |
| --- | --- | --- |
| BPF_MS | `ProcessDefinition-T_814320492` | 2338–2341 |
| CHR_OP | `CandidateSerial-To_1786704890`、`InspectionExecutio_1604663079`、`TimeBasedInspectio_1883287830` | 340–343、1224–1227、3062–3065 |
| DEF_MS | `Attachment-To-Failu_673408799`、`Failure-To-Quality_1866271857` | 156–159、1030–1033 |
| EQU_MS | `EquipmentGroupConf_1916788568` | 786–789 |
| EQU_OP | `EquipmentGroup-To-_1926046055` | 808–811 |
| LBM_MS | `LabelPrinter-To-La_1567089912` | 1390–1393 |
| PRM_MS | `Person-To-PersonGro_695832532` | 2202–2205 |
| TSK_MS | `TaskDefinition-To-_1465469215` | 3022–3025 |
| UDM_RF | `StatusBehaviorDefi_1235314484` | 2802–2805 |

**项目事实：** 查询 `ProcessDefinition` 时，`Design.Model` 由同表列 `Model.Design` 填充。通过 `Includes` 加载 `ProcessContextDefinition.ProcessDefinitions` 时，导航只负责加载关联的流程定义。该查询同时选出流程定义的同表值对象列，`AddOpcenterMappings()` 会把 `Model.Design` 作为一个完整的物理列名处理。

## 尚未登记的公开类型

**当前证据限制：** 以下类型的实体全名、独立表归属、共享表判别条件或字段映射无法通过现有结构确认。应用契约类型也列在下面，便于区分范围。

| 类型 | 待核实事项 |
| --- | --- |
| Apps.BPFlow.Contracts.CorrelatedEntityInfo | 接口契约，当前资料没有独立物理表证据 |
| Apps.PICore.Contracts.EntityAssociatedToProcessDefinitionParameterType | 接口契约，当前资料没有独立物理表证据 |
| Librarys.CHR_MS.Entities.AttributiveCharacteristicSpecification | 特性规格的子类型列共表，待核对判别列规则 |
| Librarys.CHR_MS.Entities.CharacteristicRepresentation | TimeBasedMandatoryInspectionWarningValue 缺少唯一物理列，TimeBasedMandatoryInspectionWarningUoM 缺少唯一物理列 |
| Librarys.CHR_MS.Entities.VariableCharacteristicSpecification | 共表及类型专属字段已确认，目标库判别值待核实 |
| Librarys.CHR_MS.Entities.VisualCharacteristicSpecification | 共表及类型专属字段已确认，目标库判别值待核实 |
| Librarys.CHR_OPCUA_MS.Entities.WIForOPCUA_CharacteristicRepresentationAutomationNodeInstance | 工作簿未给出实体全名到业务表的对应 |
| Librarys.DEF_EQU_MS.Entities.DefectEquipment_FailureEquipmentConfigurationAssociation | 工作簿未给出实体全名到业务表的对应 |
| Librarys.DEF_MAT_MS.Entities.DefectMaterial_FailureMaterialAssociation | 工作簿未给出实体全名到业务表的对应 |
| Librarys.DEF_MS.Entities.GeneralQualityAction | 共表及类型专属字段已确认，目标库判别值待核实 |
| Librarys.DOC_MS.Contracts.EntityLinkToCopyParameterType | 接口契约，当前资料没有独立物理表证据 |
| Librarys.Foundation.File | Foundation 文件相关类型，当前资料没有独立物理表证据 |
| Librarys.Foundation.Folder | Foundation 文件相关类型，当前资料没有独立物理表证据 |
| Librarys.PICore_MS.Entities.OperationMaterialSpecificationInspectionDefinition | 工作簿未给出实体全名到业务表的对应 |
| Librarys.PIOrder_OP.Entities.OrderOperation | 共享或多个物理表，需核对判别列和实体范围 |
| Librarys.ProcessHistorian_OP.Entities.HistorianContextHistory | 工作簿未给出实体全名到业务表的对应 |
| Librarys.SistarDriver.Entities.AutomationMessage | 工作簿未给出实体全名到业务表的对应 |
| Librarys.UDM_RF.Contracts.LinkToRevisonedEntity | 接口契约，当前资料没有独立物理表证据 |

## 仍需补证的字段和关系

**当前证据限制：** 下面列出的复杂属性缺少可核对的完整同表列映射。实体的已验证标量仍可读取。

| 实体 | 复杂属性 |
| --- | --- |
| BPF_OP.Entities.WorkProcessElement | LoopCharacteristics |
| UDM_MS.Entities.BillOfMaterials | ReferenceQuantity |
| UDM_MS.Entities.BillOfMaterialsItem | Alternative |
| WI_MS.Entities.WI_ESScenario | ScenarioConfiguration |
| WI_OP.Entities.WorkInstructionStep | ScenarioConfiguration |

**当前证据限制：** 其余 24 个属性分别缺少物理方向或目标模型依据。文件引用的同表 ID 已有列映射。

| 实体 | 待核实导航 | 待核实事项 |
| --- | --- | --- |
| CHR_MS.Entities.CharacteristicRepresentationFrequency | CharacteristicRepresentation | 目标映射 |
| CHR_MS.Entities.CharacteristicRepresentationReferencedEquipment | CharacteristicRepresentation | 目标映射 |
| CHR_MS.Entities.CharacteristicRepresentationReferencedMaterial | CharacteristicRepresentation | 目标映射 |
| CHR_MS.Entities.CharacteristicSpecification | CharacteristicRepresentations | 目标映射 |
| CHR_MS.Entities.InspectionOperation | CharacteristicRepresentations | 目标映射 |
| CHR_OP.Entities.InspectionSample | Sketch_Id, MasterSketch_Id | 文件对象映射 |
| DEF_MS.Entities.Attachment | FileAttachment_Id, IconAttachment_Id | 文件对象映射 |
| DOC_MS.Entities.Document | Icon_Id, LocalFile_Id | 文件对象映射 |
| EQU_MS.Entities.EquipmentGroupConfiguration | EquipmentGroupConfigurationParents, EquipmentGroupConfigurationChildren | 父子对应的关联表左右键 |
| HNS_MS.Entities.HazardAndSafetyPictogram | Icon_Id | 文件对象映射 |
| LBM_MS.Entities.LabelTemplate | SourceFile_Id | 文件对象映射 |
| LBM_OP.Entities.LabelPrintHistory | LabelTemplateSourceFile_Id | 文件对象映射 |
| MAT_MS.Entities.MaterialGroup | MaterialGroupParents, MaterialGroupChildren | 父子对应的关联表左右键 |
| PICore_MS.Entities.OperationMaterialSpecification | InspectionDefinitions | 目标映射 |
| PIOrder_OP.Entities.Order | Operations | 目标映射 |
| PIOrder_OP.Entities.OrderOperationEquipmentRequirement | OrderOperation | 目标映射 |
| PIOrder_OP.Entities.OrderOperationMaterialRequirement | OrderOperation | 目标映射 |
| PIOrder_OP.Entities.OrderOperationParameterRequirement | OrderOperation | 目标映射 |
| PRM_MS.Entities.Person | Image_Id | 文件对象映射 |
