# OP 系统模型对照

**项目事实：** 本表以 OP2307 功能块参考、现有 Opcenter.Sdk 实体及目标 SQL Server 库 EXPR 的对照工作簿为范围。沿用《OP系统模型》的业务分组及三列格式，补入 ReferenceData、MasterData、OperationalData、平台模型和项目扩展。

共 **383** 条，**371** 条列出已核对的表或关联表，涉及 **344** 张物理表，**6** 条物理映射待核实。另有 **2** 条已确认底层业务表的 App 读取模型及 **4** 条参数或关联模型。

- **项目事实：** 表名按目标库 dbo 下的实际标识原样保留。实体名称与表的直接对应见《对照表.xlsx》Sheet1。结构核对使用 Sheet3 列结构、Sheet4 外键与 OP 模型；外键关系用于确认关联表。
- **通用规则：** 同一物理表可承载多个模型。标记「共享」的条目需要结合根实体外键、扩展字段及适用的判别条件查询。Facet 表示附加在其他实体上的扩展。
- **当前证据限制：** 「待核实」表示模型已收录，现有资料无法唯一确认目标库中的物理映射。清单按现有证据覆盖已收录模型。App 读取模型仅标出已复核条目。Command、Reading Function、未确认安装的可选组件和未命名的底层辅助表暂未逐项展开。字段级映射、SqlSugar 适配和 OData 发布范围各自需要验证。

## 目录

- [Custom · 项目扩展](#custom)
- [Custom Plan · 项目计划排产](#custom-plan)
- [Work Master · 工作主项与工序目录](#work-master)
- [Work Order · 工单与工序执行](#work-order)
- [Process · 流程与任务](#process)
- [Work Instruction · 作业指导书](#work-instruction)
- [Step Flow · 步骤流](#step-flow)
- [Order · 外部生产单据](#order)
- [Material Engineering · 物料工程与 BOM](#material-engineering)
- [Material Runtime · 物料批次与追踪单元](#material-runtime)
- [MTU Operation · MTU 操作追踪](#mtu-operation)
- [Quality Engineering · 质量工程与检验定义](#quality-engineering)
- [Quality Runtime · 检验执行与外部采样](#quality-runtime)
- [Defect · 缺陷与质量措施](#defect)
- [Electronic Signature · 电子签名](#electronic-signature)
- [Configuration · 应用配置与生产上下文](#configuration)
- [Signals · 信号规则](#signals)
- [Equipment · 设备工程与运行](#equipment)
- [Automation · 自动化与系统互操作](#automation)
- [Print · 标签打印](#print)
- [Barcode · 条码规则与读取](#barcode)
- [Person · 人员与人员组](#person)
- [Status · 状态机](#status)
- [Numbering & UoM · 自动编号与计量单位](#numbering--uom)
- [Documents & Safety · 文档与危险安全](#documents--safety)
- [Foundation · 平台基础数据](#foundation)
- [Log · 应用、生产历史与维护日志](#log)
- [本次复核来源](#本次复核来源)
- [仍待核实](#仍待核实)

## Custom

项目扩展

| 模型 | 数据库表 | 描述 |
| --- | --- | --- |
| `AlternativeMaterials`（WtBasicData） | `[dbo].[OperationMaterialSp_703383387]`（共享） | 工作主项工序物料规格的替代料扩展，记录该规格的替代标志及所关联的原规格。 |
| `OperationMaterialSpecificationExtended`（WtBasicData） | `[dbo].[OperationMaterialSp_703383387]`（共享） | 工序物料规格的项目扩展，补充虚项、容差及固定添加量等配置。 |
| `ActualMaterialMTUTransfer`（WtCustomTask） | `[dbo].[ActualMaterialMTUFa_856721504]`（共享） | 实际物料 MTU 的消耗或产出报工扩展，记录提交与撤回、凭证和处理状态。 |
| `ActualWastageMaterialMTU`（WtCustomTask） | `[dbo].[ActualMaterialMTUFa_856721504]`（共享） | 实际物料 MTU 的损耗扩展，保存损耗业务的记录字段。 |
| `WorkOrderOperationMaterialRequirementSupplement`（WtOPHelper） | `[dbo].[WorkOrderOperation_1711901002]`（共享） | 工单工序物料需求的项目扩展，补充批号、容差等现场执行字段。 |
| `WorkOrderOperationSupplement`（WtOPHelper） | `[dbo].[WorkOrderOperation_1396136903]`（共享） | 工单工序的项目扩展，补充工序组标识及名称。 |
| `WorkMasterOperationExtended`（WtBasicData） | `[dbo].[WorkMasterOperatio_1232694174]` | 工作主项工序的项目扩展，补充工序组标识及名称。 |
| `MaterialSpecificationExpand`（WtBasicData） | `[dbo].[MaterialSpecificati_265022515]` | 物料规格扩展，按物料与规格编号保存扩展规格项和值。 |
| `InteroperationConfiguration`（WtProductionData） | `[dbo].[InteroperationConf_1647523684]` | 外部接口的对接配置，定义提供方、方向、地址及日志记录级别。 |
| `InteroperationLog`（WtProductionData） | `[dbo].[InteroperationLog_W_531685830]` | 外部接口调用明细，记录请求响应、执行结果、耗时与异常。 |
| `InspectionDetail`（WtProductionData） | `[dbo].[InspectionDetail_We_288935005]` | 项目检验明细，关联工单工序、批次、样品条码及检验方案。 |
| `BillOfMaterialsItemExtension`（项目扩展） | `[dbo].[BillOfMaterialsIte_1111824710]`（结构核对） | 物料清单项目的扩展，保存替代标识和主物料编号。 模型名沿用参考稿，列和外键支持该用途，完整 EntityType 待核实。 |
| `RecordMain`（WtCustomTask） | `[dbo].[RecordMain_Wellthi_1941075313]` | 项目自定义记录抬头，保存业务标识，可关联工单、工序及任务。 |
| `RecordRow`（WtCustomTask） | `[dbo].[RecordRow_Wellthin_1373857447]` | 自定义记录的明细行，记录行标识、名称和顺序。 |
| `RecordRowDetail`（WtCustomTask） | `[dbo].[RecordRowDetail_Wel_259522439]` | 记录行中的字段明细，保存填写值、默认值和数据类型。 |
| `WorkOrderProductOutput`（WtOPHelper） | `[dbo].[WorkOrderProductOut_719488464]` | 工单产出记录，汇集批次、设备、产出物料及客户物料相关信息。 |
| `InventoryContrast`（WtProductionData） | `[dbo].[InventoryContrast_W_582225672]` | 库存对照记录，按物料批次和仓库核对 ERP、MES 数量及未过账量。 |
| `LineSideInventoryConfiguration`（WtProductionData） | `[dbo].[LineSideInventoryCon_90892123]` | 按物料及工位设备维护线边库存的上下限、安全库存和标准补货量。 |
| `ReplenishmentRuleConfiguration`（WtProductionData） | `[dbo].[ReplenishmentRuleCo_713659486]` | 项目补货规则，维护生效期、运行周期及每次补货量的上下限。 |
| `FilterElementConfiguration`（WtFilter） | `[dbo].[FilterElementConfig_495820145]` | 按设备和滤芯物料维护过滤配置，记录压差、批数、过滤量和激活相关限制。 |
| `FilterRunningRecord`（WtFilter） | `[dbo].[FilterRunningRecor_1044711042]` | 滤芯运行记录，保存滤芯 MTU、生产线、激活有效期、已用批数和过滤量。 |
| `FilterActivationRecord`（WtFilter） | `[dbo].[FilterActivationRe_1345682799]` | 滤芯激活记录，保存起止时间、设备及激活所用 MTU，可追溯运行记录。 |
| `FilterUsageRecord`（WtFilter） | `[dbo].[FilterUsageRecord__1660426765]` | 滤芯使用明细，关联滤芯运行记录、任务、工单及批次。 |
| `AlarmTemplateConfiguration`（WtAlarmService） | `[dbo].[AlarmTemplateConfig_533280682]` | 项目告警模板，维护告警编码、名称、上级编码以及冻结配置。 |

## Custom Plan

项目计划排产

| 模型 | 数据库表 | 描述 |
| --- | --- | --- |
| `ProductionCapacity`（WtAS） | `[dbo].[ProductionCapacity__350527143]` | 按物料和设备设置产能、处理时长、产能上下限及固定损耗。 |
| `ProductionPlan`（WtAS） | `[dbo].[ProductionPlan_Wel_1230458420]` | 项目生产计划抬头，记录计划来源、生产物料、设备、数量及起止时间。 |
| `PlanOrder`（WtAS） | `[dbo].[PlanOrder_Wellthini_932646261]` | 排产使用的计划工单，记录计划来源、物料、BOM、设备和排产时段。 |
| `POrderMaterials`（WtAS） | `[dbo].[POrderMaterials_We_2065799408]` | 计划工单的物料需求明细，记录需求日期、需求量、标准用量及单位。 |
| `PlanOrderWorkMasterMapping`（WtAS） | `[dbo].[PlanOrderWorkMaste_1917027303]` | 计划工单与工作主项之间的选用关系，记录对应物料及工作主项版本。 |
| `GeneratePlanOrderBySemiLog`（WtAS） | `[dbo].[GeneratePlanOrderB_1577525807]` | 半成品计划工单生成的请求记录，保存请求内容及工单标识集合。 |
| `PlanOrderCustomerMapping`（WtAS） | `[dbo].[PlanOrderCustomerM_1629578300]` | 计划工单中的客户物料对照，保存客户标识、客户料号、单位及外部品牌。 |
| `FinalPlanOrderMergedLink`（WtAS） | `[dbo].[FinalPlanOrderMerg_2133098573]` | 计划工单合并的关联明细，记录计划、计划工单标识及对应数量。 |
| `PlantPlanTimetable`（WtAS） | `[dbo].[PlantPlanTimetable__196590148]` | 工厂排产时段配置，记录时段类型、起止时间及是否可用于排产。 |

## Work Master

工作主项与工序目录

| 模型 | 数据库表 | 描述 |
| --- | --- | --- |
| `WorkMaster`（PICore_MS） | `[dbo].[WorkMaster_Siemens_1174780169]` | 工作主项。按版本定义可复用的制造过程，组织工序、物料、设备和参数要求，可作为创建工单的来源。 |
| `WorkMasterHeaderParameter`（PICore_MS） | `[dbo].[WorkMasterHeaderPa_1578763129]` | 工作主项抬头参数。引用参数目录，可在当前工作主项上重设目标值及限值。 |
| `WorkMasterToInspectionMasterPlan`（PICore_MS） | `[dbo].[WorkMasterToInspec_1101656130]` | 工作主项与检验主计划的关联，保存计划标识和版本。 |
| `WorkMasterOperation`（PICore_MS） | `[dbo].[WorkMasterOperatio_1511147805]` | 工作主项中的工序编排项，引用工序定义或下级工作主项，并配置可计划、可执行等属性。 |
| `WorkMasterOperationToProcessDefinition`（PICore_MS） | `[dbo].[WorkMasterOperation_346406093]` | 工作主项工序与流程定义的关联，记录流程版本和是否用于手动执行。 |
| `Operation`（UDM_MS） | `[dbo].[Operation_Siemens__1738138217]` | 可独立维护版本的工序目录项，可由多个工作主项引用。 |
| `OperationUserField`（UDM_MS） | `[dbo].[OperationUserField_1786799055]` | 工序目录项的工艺参数，记录参数标识、类型和值。 |
| `OperationToProcessDefinition`（PICore_MS） | `[dbo].[OperationToProcess_1829946536]` | 工序目录项与流程定义的关联，记录流程版本，可在多个工作主项中复用。 |
| `OperationParameterSpecification`（PICore_MS） | `[dbo].[OperationParameterS_930477667]` | 工作主项工序的参数规格，记录目标、单位、容差和限值，可引用参数目录。 |
| `OperationMaterialSpecification`（PICore_MS） | `[dbo].[OperationMaterialS_1527521490]` | 工作主项工序的物料规格，记录物料或 BOM 项目、数量、方向和用途。 |
| `OperationMaterialSpecificationDirection`（PICore_MS） | `[dbo].[OperationMaterialS_1724520051]` | 物料规格方向字典。系统预置投入和产出，亦可定义自有方向。 |
| `OperationMaterialSpecificationUsage`（PICore_MS） | `[dbo].[OperationMaterialS_1840065191]`（结构核对） | 物料规格的用途字典，供工序物料规格引用。 |
| `OperationMaterialSpecificationInspectionDefinition`（PICore_MS） | `[dbo].[OperationMaterialS_1883626691]`（结构核对） | 将工作主项工序的物料规格关联到指定版本的检验定义。 |
| `OperationEquipmentSpecification`（PICore_MS） | `[dbo].[OperationEquipmentS_348945849]` | 工作主项工序的设备规格，指定设备、设备组或主要设备要求。 |
| `ParametersCatalogue`（PICore_MS） | `[dbo].[ParametersCatalogue_679212484]` | 工艺参数目录，集中维护参数标识、数据类型、默认目标、单位和限值。 |
| `ProcessDefinitionEntityAssociation`（PICore_MS） | `[dbo].[ProcessDefinitionE_1531735974]`（结构核对） | 为制造实体关联可使用的流程定义，同时记录双方的标识及适用版本。 |
| `ProcessDefinitionParametersMapping`（PICore_MS · Facet） | `[dbo].[OperationParameter_2018126084]`（Facet） | 设计阶段的参数绑定，将工序参数规格对应到已关联流程定义的参数。 [复核来源](#本次复核来源) |

## Work Order

工单与工序执行

| 模型 | 数据库表 | 描述 |
| --- | --- | --- |
| `WorkOrder`（UDM_OP） | `[dbo].[WorkOrder_Siemens_S_552758459]` | 生产工单抬头，记录产品物料及版本、计划数量、批次、BOM 和当前状态。 |
| `WorkOrderExtended`（PICore_OP · Facet） | `[dbo].[WorkOrderFacet_Siem_649674359]` | 工单的计划与执行扩展，补充时间、来源工作主项或工单，以及相关生产单据。 |
| `WorkOrderContext`（UDM_OP） | `[dbo].[WorkOrderContext_S_1406918012]` | 任务上的工单上下文，记录创建该任务时所关联的工单与工序标识。 |
| `WorkOrderUserField`（UDM_OP） | `[dbo].[WorkOrderUserField__677382887]` | 工单抬头的自定义字段，按字段标识保存类型和值。 |
| `WorkOrderHeaderParameter`（PICore_OP） | `[dbo].[WorkOrderHeaderPar_1415093556]` | 从工作主项继承至工单抬头的参数，记录目标、实际值及相关限值。 |
| `WorkOrderOperation`（UDM_OP） | `[dbo].[WorkOrderOperation__171792286]` | 工单下的执行工序，记录执行顺序、引用的工序版本、设备和运行状态。 |
| `WorkOrderOperationExtended`（PICore_OP · Facet） | `[dbo].[WorkOrderOperation_1396136903]`（共享） | 工单工序的执行扩展，补充运行时间及是否参与状态传播。 |
| `WorkOrderOperationUserField`（UDM_OP） | `[dbo].[WorkOrderOperationUs_34178630]`（结构核对） | 工单工序的自定义字段，按字段标识保存类型和值。 |
| `WorkOrderOperationWorkProcess`（PICore_OP） | `[dbo].[WorkOrderOperation_1504451725]` | 记录工单工序使用的流程定义版本、关联的运行流程以及手动执行配置。 |
| `WorkOrderOperationParameterSpecification`（PICore_OP） | `[dbo].[WorkOrderOperation_1075185191]` | 工单工序的参数要求和采集配置，可关联任务参数或运行流程变量。 |
| `WorkProcessParametersMapping`（PICore_OP · Facet） | `[dbo].[WorkOrderOperationP_667639651]`（Facet） | 由已关联流程定义创建工作流程时，保存工序参数规格与实际工作流程参数的绑定。 [复核来源](#本次复核来源) |
| `WorkOrderOperationMaterialRequirement`（UDM_OP） | `[dbo].[WorkOrderOperation_2072960688]` | 工单工序的计划物料需求，记录物料或物料组、物料版本、需求量和顺序。 |
| `WorkOrderOperationMaterialRequirementExtended`（PICore_OP · Facet） | `[dbo].[WorkOrderOperation_1711901002]`（共享） | 工序物料需求的扩展，补充方向、用途、来源 BOM 项目及候选设备或设备图。 |
| `MaterialRequirementMTU`（PICore_OP） | `[dbo].[MaterialRequiremen_2042899922]` | 为工序物料需求指定候选批次或 MTU，可记录其数量和设备位置。 |
| `WorkOrderOperationInspectionRequirement`（PICore_OP） | `[dbo].[WorkOrderOperationI_705622714]`（结构核对） | 在工单工序的物料需求上登记要执行的检验定义及版本。 |
| `WorkOrderOperationEquipmentRequirement`（PICore_OP） | `[dbo].[WorkOrderOperationEq_36425342]` | 工单工序的计划设备需求，可指定设备组、设备和计划准备时间。 |
| `WorkOrderOperationActualEquipment`（PICore_OP） | `[dbo].[WorkOrderOperation_1945809747]`（结构核对） | 运行时实际使用的设备记录，可与对应的计划设备需求核对。 |
| `WorkOrderOperationActualMaterial`（PICore_OP） | `[dbo].[WorkOrderOperation_1724462461]` | 运行时与工单工序关联的实际物料记录，保存物料、方向和数量等。 |
| `ActualMaterialMTU`（PICore_OP） | `[dbo].[ActualMaterialMTU__1871174980]` | 实际物料记录的批次或 MTU 明细，保存数量、设备以及可选的聚合单元。 |
| `InspectionOrderToWorkOrder`（PICore_OP） | `[dbo].[InspectionOrderToWo_158989701]`（结构核对） | 把运行态检验单关联到生产工单，用于从生产执行追溯检验单。 |
| `OperationalDataTemplate`（UDM_OP） | `[dbo].[OperationalDataTem_1840320327]`（基类存储，共享） | 运行数据模板的通用模型，提供默认状态机和用户字段。 已确认的子类为工单模板。 [复核来源](#本次复核来源) |
| `OperationalDataTemplateUserField`（UDM_OP） | `[dbo].[OperationalDataTem_2012634328]` | 运行数据模板预定义的用户字段，记录类型与默认值。 |
| `WorkOrderTemplate`（UDM_OP） | `[dbo].[OperationalDataTem_1840320327]`（共享） | 用于创建工单的模板，可预设状态机和工单用户字段。 |

## Process

流程与任务

| 模型 | 数据库表 | 描述 |
| --- | --- | --- |
| `TaskContextDefinition`（TSK_MS） | `[dbo].[TaskContextDefinit_1640870777]` | 定义任务可以承载的上下文类型及字段，供任务定义关联。 |
| `TaskContextDefinitionUserField`（TSK_MS） | `[dbo].[TaskContextDefiniti_958191086]` | 任务上下文定义中的单个用户字段，规定字段类型和默认值。 |
| `TaskDefinition`（TSK_MS） | `[dbo].[TaskDefinition_Sieme_81158749]` | 任务的设计态定义，记录版本、任务类型和相关界面配置，用于创建运行态任务。 |
| `TaskDefinitionParameter`（TSK_MS） | `[dbo].[TaskDefinitionParam_745321786]` | 任务定义中的输入或输出参数规格，包含默认值、单位、方向和只读配置。 |
| `TaskType`（TSK_MS） | `[dbo].[TaskType_Siemens_S_1938738239]` | 将具有共同界面、关联实体类型或执行行为的任务定义归类。 |
| `ProcessContextDefinition`（BPF_MS） | `[dbo].[ProcessContextDefin_744805288]` | 规定工作流程上下文的结构及关联实体类型，供流程定义引用。 |
| `ProcessContextDefinitionUserField`（BPF_MS） | `[dbo].[ProcessContextDefini_97885851]` | 流程上下文定义中的字段规格，规定字段标识、类型和默认值。 |
| `ProcessDefinition`（BPF_MS） | `[dbo].[ProcessDefinition__1680138349]` | 版本化的流程定义，保存设计模型、执行属性、参数及关联的上下文定义。 |
| `ProcessDefinitionParameter`（BPF_MS） | `[dbo].[ProcessDefinitionP_2065629592]` | 定义流程的输入或输出参数及其默认值、类型、单位和方向。 |
| `ProcessTemplate`（BPF_MS） | `[dbo].[ProcessTemplate_Sie_808422097]` | 创建流程定义的工程模板，提供预置参数和默认模板标记。 |
| `ProcessTemplateParameter`（BPF_MS） | `[dbo].[ProcessTemplatePar_1449413655]`（结构核对） | 流程模板中的参数默认配置，作为新建流程定义的起点。 |
| `TaskContext`（TSK_OP） | `[dbo].[TaskContext_Siemens_395418495]` | 任务实例的运行上下文，关联任务、上下文定义及实际字段值。 |
| `TaskContextUserField`（TSK_OP） | `[dbo].[TaskContextUserFie_1378904516]` | 运行态任务上下文中的用户字段，记录该任务的实际值。 |
| `Task`（TSK_OP） | `[dbo].[Task_Siemens_Simati_357457326]` | 由任务定义创建的执行实例，记录定义版本、运行状态、设备和界面配置。 |
| `TaskParameter`（TSK_OP） | `[dbo].[TaskParameter_Sieme_400426804]` | 任务实例的输入或输出参数，保存运行值、单位和方向。 |
| `WorkProcess`（BPF_OP） | `[dbo].[WorkProcess_Siemen_1784161351]` | 工作流程执行实例，引用流程定义及版本，保存状态和父子流程关系。 |
| `WorkProcessContext`（BPF_OP） | `[dbo].[WorkProcessContext_1676070624]` | 工作流程实例的运行上下文，可关联上下文定义并容纳用户字段。 |
| `WorkProcessContextUserField`（BPF_OP） | `[dbo].[WorkProcessContextU_899726672]` | 工作流程上下文中的用户字段，保存该实例使用的实际值。 |
| `WorkProcessElement`（BPF_OP · 内部） | `[dbo].[WorkProcessElement__629441486]` | 流程引擎内部的模型元素，描述活动、事件或网关等执行节点。 |
| `WorkProcessFlowElementToken`（BPF_OP · 内部） | `[dbo].[WorkProcessFlowElem_253172817]` | 流程引擎内部的节点执行令牌，记录运行轮次、关联实体、执行状态和错误。 |
| `WorkProcessElementDataAssociation`（BPF_OP） | `[dbo].[WorkProcessElement_1338076852]` | 流程引擎内部的数据绑定，连接节点使用的变量、表达式或常量。 |
| `WorkProcessLink`（BPF_OP · 内部） | `[dbo].[WorkProcessLink_Si_1820059210]` | 流程引擎内部的节点连线，记录起点、终点、条件和优先级。 |
| `WorkProcessModel`（BPF_OP · 内部） | `[dbo].[WorkProcessModel_S_2133967606]` | 流程引擎内部的 BPMN 模型，保存流程定义版本和可执行设计。 |
| `WorkProcessSequenceFlowToken`（BPF_OP · 内部） | `[dbo].[WorkProcessSequenc_1315172692]` | 流程引擎内部的顺序流令牌，记录连线推进到目标节点的状态。 |
| `WorkProcessVariable`（BPF_OP · 内部） | `[dbo].[WorkProcessVariable_519271362]` | 流程引擎内部的运行变量，保存作用域、实际值、类型和方向。 |
| `WorkflowGateway`（TSK_OP · 内部） | `[dbo].[WorkflowGateway_Siem_11748377]` | 任务引擎内部的网关记录，用于统计同级分支及继续、阻塞计数。 |
| `SearchTaskDefinition`（SearchTask_MS · Facet） | `[dbo].[TaskDefinitionFace_1176040152]`（共享） | 搜索任务定义的扩展，配置运行时搜索界面的布局与行为。 |
| `SearchTask`（SearchTask_OP · Facet） | `[dbo].[TaskFacet_Siemens__1701992305]`（Facet，共享） | 搜索任务运行实例的扩展，保存执行画面所需的布局及行为配置。 [复核来源](#本次复核来源) |

## Work Instruction

作业指导书

| 模型 | 数据库表 | 描述 |
| --- | --- | --- |
| `WorkInstructionDefinition`（WI_MS） | `[dbo].[WorkInstructionDefi_275522137]` | 作业指导书的设计态定义，记录版本、设计内容、参数与可执行状态。 |
| `WorkInstructionDefinitionParameter`（WI_MS） | `[dbo].[WorkInstructionDef_1524179104]` | 作业指导书定义的输入或输出参数，规定类型、单位及默认值。 |
| `WorkInstructionTemplate`（WI_MS） | `[dbo].[WorkInstructionTemp_226587936]`（结构核对） | 创建作业指导书定义时使用的模板，包含可复用的参数配置。 |
| `WorkInstructionTemplateParameter`（WI_MS） | `[dbo].[WorkInstructionTemp_728948989]`（结构核对） | 作业指导书模板的单个参数，提供定义阶段的默认值与方向。 |
| `WorkInstruction`（WI_OP） | `[dbo].[WorkInstruction_Si_1625357712]` | 作业指导书的运行实例，关联定义版本并记录执行状态、章节和参数。 |
| `WorkInstructionParameter`（WI_OP） | `[dbo].[WorkInstructionPara_177782920]` | 运行态作业指导书参数，保存执行时的实际参数值及方向。 |
| `WorkInstructionSection`（WI_OP） | `[dbo].[WorkInstructionSect_440022636]` | 指导书运行实例中的章节，组织步骤并记录完成状态及执行人。 |
| `WorkInstructionStep`（WI_OP） | `[dbo].[WorkInstructionStep_378352642]` | 章节内的运行步骤，保存操作说明、执行顺序、确认状态和电子签名关联。 |
| `WorkInstructionStepItem`（WI_OP） | `[dbo].[WorkInstructionStepIt_1299831]` | 采集步骤中的输入或显示项，保存数值、单位、类型、控件和读写约束。 |
| `WorkInstructionStepItemLimit`（WI_OP） | `[dbo].[WorkInstructionStep_626862590]` | 采集项的目标值、规格限和预警限，也可配置动态绑定。 |
| `WI_ESScenario`（WI_MS） | `[dbo].[WI_ESScenario_Siem_1000630785]` | 作业指导书设计元素与电子签名方案的关联。 |
| `WIReference`（WI_TASK_OP） | `[dbo].[WIReference_Siemen_1084886858]` | 任务与运行态作业指导书实例的引用，供任务定位应执行的指导书。 SDK 类型名为 `WITask_WIReference`。 |

## Step Flow

步骤流

| 模型 | 数据库表 | 描述 |
| --- | --- | --- |
| `StepFlowDefinition`（StepFlow_MS） | `[dbo].[StepFlowDefinition_1453777630]` | 步骤流的设计定义，组织步骤定义及其转换关系。 |
| `StepDefinition`（StepFlow_MS） | `[dbo].[StepDefinition_Sie_1141358142]` | 步骤流中的设计步骤，可配置界面来源、启动状态、参数和取消后的目标步骤。 |
| `StepDefinitionTransition`（StepFlow_MS） | `[dbo].[StepDefinitionTran_1001639164]` | 设计态的步骤转换，从某个步骤定义指向同一流程中的目标步骤定义。 |
| `StepTemplate`（StepFlow_MS） | `[dbo].[StepTemplate_Sieme_1526690080]` | 可复用的步骤模板，提供界面类型、来源和默认参数。 |
| `StepTemplateTransition`（StepFlow_MS） | `[dbo].[StepTemplateTransi_1286672203]` | 步骤模板中预定义的转换项，可随模板用于新设计。 |
| `StepFlow`（StepFlow_OP） | `[dbo].[StepFlow_Siemens_Opc_86902744]` | 运行态步骤流，组织实际使用的步骤和转换。 |
| `Step`（StepFlow_OP） | `[dbo].[Step_Siemens_Opcent_112561095]` | 运行态步骤，包含实际界面来源、参数和后续转换。 |
| `StepTransition`（StepFlow_OP） | `[dbo].[StepTransition_Sie_1756881917]` | 运行态转换，记录从当前步骤可进入的目标步骤。 |

## Order

外部生产单据

| 模型 | 数据库表 | 描述 |
| --- | --- | --- |
| `Order`（PIOrder_OP） | `[dbo].[Order_Siemens_Simati_69827994]` | 外部业务系统下达的生产请求，记录物料、数量、计划时间和运行状态。 |
| `OrderUserField`（PIOrder_OP） | `[dbo].[OrderUserField_Sie_1568720380]` | 生产单据的自定义字段，保存类型和值。 工作簿另列工序表，用户字段列和父单据外键在本行所列明细表中。 |
| `OrderOperation`（PIOrder_OP） | `[dbo].[OrderOperation_Sie_2000999366]` | 生产单据的工序明细，记录顺序及引用的工序版本，可为工单工序提供补充数据。 表中工序标识和指向 Order 的外键与模型吻合。 |
| `OrderOperationParameterRequirement`（PIOrder_OP） | `[dbo].[OrderOperationPara_1075375672]` | 单据工序的参数要求，记录目标值、数据类型和计量单位。 |
| `OrderOperationMaterialRequirement`（PIOrder_OP） | `[dbo].[OrderOperationMater_417492286]` | 单据工序的物料要求，记录物料版本、方向、用途和数量。 |
| `OrderOperationEquipmentRequirement`（PIOrder_OP） | `[dbo].[OrderOperationEqui_1003603520]`（结构核对） | 单据工序的设备要求，记录指定设备或设备组及顺序。 |

## Material Engineering

物料工程与 BOM

| 模型 | 数据库表 | 描述 |
| --- | --- | --- |
| `Material`（MAT_MS） | `[dbo].[Material_Siemens_Si_170253665]` | 版本化的物料主数据，定义物料编号、基础单位、属性和物料组归属。 |
| `ProcessAdditionalProperties`（PIMaterial_MS · Facet） | `[dbo].[MaterialFacet_Siem_2004883028]`（共享） | 流程工业物料扩展，补充物料在工艺使用中的附加属性。 |
| `MaterialLabeling`（MaterialLabeling_MS · Facet） | `[dbo].[MaterialFacet_Siem_2004883028]`（共享） | 物料标签扩展，指定物料使用的标签模板。 |
| `MaterialProperty`（MAT_MS） | `[dbo].[MaterialProperty_S_1277555573]` | 物料版本上的属性，记录属性名称、数据类型、值和计量单位。 |
| `MaterialPropertyAttribute`（PIMaterial_MS） | `[dbo].[MaterialPropertyAtt_706115540]` | 物料属性的下级特性，为单个属性补充元数据或附加值。 SDK 类型名为 `PIMaterial_MaterialPropertyAttribute`。 |
| `MaterialPropertyExt`（PIMaterial_MS · Facet） | `[dbo].[MaterialPropertyFac_210832078]` | 流程工业物料属性扩展，补充标准物料属性之外的工艺信息。 |
| `MaterialGroup`（MAT_MS） | `[dbo].[MaterialGroup_Siem_2035655829]` | 按业务用途组织物料的组，可形成组的父子关系。 |
| `MaterialTemplate`（MAT_MS） | `[dbo].[MaterialTemplate_Si_324870838]` | 用于新建物料定义的模板，提供默认计量单位和属性。 |
| `MaterialTemplateProperty`（MAT_MS） | `[dbo].[MaterialTemplatePr_1803757793]` | 物料模板预定义的属性，包括默认值、类型和计量单位。 |
| `BillOfMaterials`（UDM_MS） | `[dbo].[BillOfMaterials_Si_1599946022]` | 版本化的物料清单抬头，记录参考数量、清单项目和用户字段。 |
| `BillOfMaterialsExtended`（PICore_MS · Facet） | `[dbo].[BillOfMaterialsFac_1346149460]` | 物料清单的工艺扩展，记录该清单对应的产出物料信息。 |
| `BillOfMaterialsItem`（UDM_MS） | `[dbo].[BillOfMaterialsItem_740980688]` | 物料清单项目，保存组分物料或物料组、版本、用量和适用工序。 |
| `BillOfMaterialsUserField`（UDM_MS） | `[dbo].[BillOfMaterialsUser_530003866]` | 物料清单抬头的自定义字段，保存字段标识、类型和值。 |
| `BillOfMaterialsTemplate`（UDM_MS） | `[dbo].[MasterDataTemplate_1180080737]`（共享） | 物料清单模板，提供新建 BOM 时的默认配置及用户字段。 该物理表的导出类型为 BOM 模板。 |
| `MasterDataTemplate`（UDM_MS） | `[dbo].[MasterDataTemplate_1180080737]`（基类存储，共享） | 主数据模板通用模型，规定模板标识、默认标记和可配置的用户字段。 已确认的子类为 BOM 模板。 [复核来源](#本次复核来源) |
| `MasterDataTemplateUserField`（UDM_MS） | `[dbo].[MasterDataTemplate_1127642263]` | 主数据模板的下级字段，定义字段类型和默认值。 |
| 物料 ↔ 物料组（关联表） | `[dbo].[Material-To-Materia_299161986]`（外键关系） | 物料与物料组的关联表，按外键连接物料和物料组。 |

## Material Runtime

物料批次与追踪单元

| 模型 | 数据库表 | 描述 |
| --- | --- | --- |
| `MaterialLot`（MAT_OP） | `[dbo].[MaterialLot_Siemen_1503124121]` | 物料批次实例，记录对应物料版本、批次状态、数量以及所含追踪单元。 |
| `MaterialLotProcessAdditionalProperties`（PIMaterial_OP · Facet） | `[dbo].[MaterialLotFacet_S_1543842550]` | 流程工业批次扩展，保存标准批次之外的工艺附加属性。 |
| `MaterialLotProperty`（MAT_OP） | `[dbo].[MaterialLotPropert_2085247210]` | 物料批次的属性明细，保存批次级的属性值、类型和单位。 |
| `MaterialTrackingUnit`（MAT_OP） | `[dbo].[MaterialTrackingUni_494706508]` | 物料追踪单元（MTU），以标识追踪可单独管理的物料数量，可关联批次、设备和聚合单元。 |
| `MaterialTrackingUnitProperty`（MAT_OP） | `[dbo].[MaterialTrackingUn_1899383600]` | 单个 MTU 的属性明细，保存属性标识、值、类型和单位。 |
| `MaterialTrackingUnitAggregate`（MAT_OP） | `[dbo].[MaterialTrackingUni_501508027]` | MTU 聚合单元，组织多个追踪单元或下级聚合单元，记录聚合标识及设备位置。 |
| `MaterialTrackingUnitAggregateProperty`（MAT_OP） | `[dbo].[MaterialTrackingUn_1438492492]` | 聚合单元级属性，保存汇集对象的属性值和计量单位。 |
| `MaterialLotTemplate`（MAT_OP） | `[dbo].[MaterialLotTemplat_1058786999]` | 创建物料批次的模板，提供默认状态机以及一组批次属性配置。 |
| `MaterialLotTemplateProperty`（MAT_OP） | `[dbo].[MaterialLotTemplate_547805931]` | 批次模板的属性定义，提供类型、单位和默认值。 |
| `MaterialTrackingUnitTemplate`（MAT_OP） | `[dbo].[MaterialTrackingUn_1840155486]` | 创建 MTU 的模板，提供默认状态机及追踪单元属性。 |
| `MaterialTrackingUnitTemplateProperty`（MAT_OP） | `[dbo].[MaterialTrackingUn_1583982630]` | MTU 模板中的属性定义，提供值、类型和计量单位。 |
| `MaterialTrackingUnitAggregateTemplate`（MAT_OP） | `[dbo].[MaterialTrackingUni_993060729]` | 创建 MTU 聚合单元的模板，提供默认状态机和聚合属性。 |
| `MaterialTrackingUnitAggregateTemplateProperty`（MAT_OP） | `[dbo].[MaterialTrackingUn_1196636240]` | MTU 聚合模板中的属性定义，用于预置聚合实例的属性。 |
| `MaterialTrackingUnitAggregateLabeling`（MaterialLabeling_OP · Facet） | `[dbo].[MaterialTrackingUnit_70954699]` | MTU 聚合实例的标签扩展，指定打印采用的标签模板。 |
| `MaterialTrackingUnitAggregateTemplateLabeling`（MaterialLabeling_OP · Facet） | `[dbo].[MaterialTrackingUnit_50004390]` | MTU 聚合模板的标签扩展，提供新建聚合单元使用的标签模板。 |

## MTU Operation

MTU 操作追踪

| 模型 | 数据库表 | 描述 |
| --- | --- | --- |
| `MTUOperationType`（PITnT_OP） | `[dbo].[MTUOperationType_S_1999203700]` | 追踪操作类型字典，区分单元创建、移动、删除及标识建立或解除等操作。 |
| `MTUOperationMaterial`（PITnT_OP） | `[dbo].[MTUOperationMateri_1953736380]` | 一次追踪操作的源端或目标端物料信息，记录物料编号、名称和版本。 |
| `MTUOperationTracking`（PITnT_OP） | `[dbo].[MTUOperationTracki_1251369089]` | MTU 操作追踪记录，保存两端单元、数量、批次、设备及操作者。 |
| `MTUOperationTrackingProperty`（PITnT_OP） | `[dbo].[MTUOperationTracki_1982325539]` | 单条 MTU 操作记录的扩展属性，保存追踪时的业务值、类型和单位。 |
| `MTUTrackingInconsistency`（PITnT_OP） | `[dbo].[MTUTrackingInconsi_1851357508]`（结构核对） | 与 MTU 操作相关的追踪异常，记录异常代码、消息及所属操作。 |

## Quality Engineering

质量工程与检验定义

| 模型 | 数据库表 | 描述 |
| --- | --- | --- |
| `BillOfQuality`（CHR_MS） | `[dbo].[BillOfQuality_Siem_1380951739]` | 检验清单抬头，按版本组织一组要执行的检验工序，可作为检验单来源。 |
| `BoQInspectionOperationLink`（CHR_MS） | `[dbo].[BoQInspectionOperat_761254712]` | 将检验工序及其版本纳入检验清单，并指定执行顺序。 |
| `InspectionOperation`（CHR_MS） | `[dbo].[InspectionOperation_547376314]` | 版本化的检验工序定义，组织该工序下需要采用的检验定义。 |
| `InspectionOperationProcessDefintionLink`（CHR_MS） | `[dbo].[InspectionOperationP_81599221]`（结构核对） | 检验工序与流程定义的关联，记录流程标识及版本。 |
| `CharacteristicSpecification`（CHR_MS） | `[dbo].[CharacteristicSpeci_112675600]`（基类存储，共享） | 质量特性通用规格，维护特性编号、类型、关键程度及可能的缺陷。 [复核来源](#本次复核来源) |
| `AttributiveCharacteristicSpecification`（CHR_MS） | `[dbo].[CharacteristicSpeci_112675600]`（共享） | 属性型质量特性，定义以类别或判定项采集的检验对象。 |
| `VariableCharacteristicSpecification`（CHR_MS） | `[dbo].[CharacteristicSpeci_112675600]`（子类共表） | 计量型质量特性，定义需要采集数值的检验对象。 [复核来源](#本次复核来源) |
| `VisualCharacteristicSpecification`（CHR_MS） | `[dbo].[CharacteristicSpeci_112675600]`（子类共表） | 目视型质量特性，定义通过外观观察识别的检验对象。 [复核来源](#本次复核来源) |
| `Criticality`（CHR_MS） | `[dbo].[Criticality_Siemens_700643663]` | 质量特性的关键程度字典，可供不同特性规格引用。 |
| `CharacteristicRepresentation`（CHR_MS） | `[dbo].[CharacteristicRepr_1627928787]` | 检验定义，规定质量特性在运行时如何采集，包括频次、样本量和跳过配置。 表已核对，按时间触发的强制检验提醒字段仍需核对。 |
| `CharacteristicRepresentationFrequency`（CHR_MS） | `[dbo].[CharacteristicRepre_574157976]` | 检验频次类型字典，供检验定义选择采集触发方式。 |
| `CharacteristicRepresentationReferencedEquipment`（CHR_MS） | `[dbo].[CharacteristicRepre_413538556]` | 检验定义引用的生产设备标识。 |
| `CharacteristicRepresentationReferencedMaterial`（CHR_MS） | `[dbo].[CharacteristicRepre_577078516]` | 检验定义引用的物料和版本，可指定抽检量、标称值和公差。 |
| `CharacteristicRepresentation_ESScenario`（CHR_MS） | `[dbo].[CharacteristicRepr_1726957173]`（结构核对） | 检验定义与电子签名方案的关联。 [复核来源](#本次复核来源) |
| `CharacteristicFailureAssociation`（CHR_MS） | `[dbo].[CharacteristicFail_1153618594]`（结构核对） | 质量特性可登记的潜在缺陷，记录缺陷标识和说明。 |
| `FailureReference`（CHR_MS） | `[dbo].[FailureReference_Si_891881769]`（结构核对） | 将质量特性规格关联到已定义的缺陷。 [复核来源](#本次复核来源) |
| `CharacteristicRepresentationAutomationNodeInstance`（CHR_OPCUA_MS） | `[dbo].[CharacteristicRepr_1592387840]`（结构核对） | 检验定义的自动化采集扩展，保存关联的自动化节点实例信息。 [复核来源](#本次复核来源) |
| `WIForOPCUA_CharacteristicRepresentationAutomationNodeInstance`（CHR_OPCUA_MS） | —（App 读取模型） | OPC UA 采集绑定，关联检验定义、设备、节点实例和节点参数。 对应的底层业务表为 `[dbo].[CharacteristicRepr_1592387840]`。 [复核来源](#本次复核来源) |
| `QualityExecutionCharacteristicRepresentation`（Sampling_MS · Facet） | `[dbo].[CharacteristicRepre_638338769]`（Facet） | 检验定义的采样扩展，保存用于外部质量检验的采样配置。 [复核来源](#本次复核来源) |

## Quality Runtime

检验执行与外部采样

| 模型 | 数据库表 | 描述 |
| --- | --- | --- |
| `InspectionOrder`（CHR_OP） | `[dbo].[InspectionOrder_Si_2142042601]`（结构核对） | 由检验清单创建的运行态检验单，记录状态、物料或 MTU 以及下属检验工序。 |
| `InspectionOrderOperation`（CHR_OP） | `[dbo].[InspectionOrderOpe_1945494355]`（结构核对） | 检验单的执行工序，引用设计态检验工序，并记录生产设备和物料。 |
| `InspectionOrderOperationWorkProcess`（CHR_OP） | `[dbo].[InspectionOrderOper_393142955]`（结构核对） | 检验单工序与运行流程的对应，保存流程定义版本、实例和采样触发状态。 |
| `RuntimeCharacteristicRepresentation`（CHR_OP） | `[dbo].[RuntimeCharacteris_1195087565]`（结构核对） | 基于设计检验定义生成的运行记录，保存特性版本、采集方式及执行属性。 |
| `RuntimeCharacteristicRepresentationContainer`（CHR_OP） | `[dbo].[RuntimeCharacteristi_58800709]`（结构核对） | 集中组织多条运行态检验定义，供同一检验执行场景引用。 [复核来源](#本次复核来源) |
| `RuntimeCharacteristicRepresentationAutomationNodeInstance`（CHR_OPCUA_OP） | `[dbo].[RuntimeCharacteris_2076052888]`（结构核对） | 运行态检验定义的自动化采集扩展，记录实际关联的节点实例。 [复核来源](#本次复核来源) |
| `InspectionAcquisitionContext`（CHR_OP） | `[dbo].[InspectionAcquisiti_557646680]`（结构核对） | 一次检验采集使用的上下文，记录物料版本、设备、运行检验定义及样本。 [复核来源](#本次复核来源) |
| `InspectionExecutionEngine`（CHR_OP） | `[dbo].[InspectionExecutio_1268541852]`（结构核对） | 检验运行引擎的执行记录，关联当前检验定义、设备、物料及工单或检验单。 [复核来源](#本次复核来源) |
| `TimeBasedInspectionExecutionEngine`（CHR_OP） | `[dbo].[TimeBasedInspection_505718701]`（结构核对） | 按时间触发的检验执行记录，保存频次、提醒阈值及定时器状态。 [复核来源](#本次复核来源) |
| `PartBasedInspectionExecutionCriteria`（CHR_OP） | `[dbo].[PartBasedInspectio_1576723625]` | 按件数触发检验时使用的执行判据，与相应的检验执行记录关联。 |
| `PartBasedChrReprContainer`（CHR_OP） | `[dbo].[PartBasedChrReprCon_649761839]`（结构核对） | 按件检验的运行容器，组织执行引擎与候选序列号。 [复核来源](#本次复核来源) |
| `CandidateSerial`（CHR_OP） | `[dbo].[CandidateSerial_Si_1322327770]`（结构核对） | 候选受检件的序列号及其已关联的容器、检验次数。 [复核来源](#本次复核来源) |
| `InspectionSample`（CHR_OP） | `[dbo].[InspectionSample_S_1984849077]`（结构核对） | 运行检验的已采集样本，记录采集人员、时间、越限、签名及确认状态。 |
| `InspectionValue`（CHR_OP） | `[dbo].[InspectionValue_Siem_97476695]`（结构核对） | 单个检验样本的测量值，保存属性型或计量型结果及其 MTU 和人员。 |
| `VisualDetectedFailure`（CHR_OP） | `[dbo].[VisualDetectedFailu_686437194]`（结构核对） | 目视检验中发现的缺陷，记录缺陷、数量、位置及所属样本。 |
| `Coordinates`（CHR_OP） | `[dbo].[Coordinates_Siemen_1637281353]`（结构核对） | 目视缺陷的坐标明细，用于定位样品图上的发现位置。 [复核来源](#本次复核来源) |
| `Sample`（Sampling_OP） | `[dbo].[Sample_Siemens_Opce_108366506]`（结构核对） | 作为 MTU 送外部系统检验的样品，记录来源单元、物料、数量和送检状态。 |
| `SampleResult`（Sampling_OP） | `[dbo].[SampleResult_Sieme_2054851575]`（结构核对） | 外部系统返回的样品检验结果，保存结论、复检信息和完成时间。 |
| `ParameterGroup`（Sampling_OP） | `[dbo].[ParameterGroup_Sie_1984142957]`（结构核对） | 外部样品检验结果的参数分组。 [复核来源](#本次复核来源) |
| `ResultParameter`（Sampling_OP） | `[dbo].[ResultParameter_Si_1808344069]`（结构核对） | 外部样品检验结果中的单项参数及其结果值。 [复核来源](#本次复核来源) |
| `SampleInfoCard`（Sampling_OP） | `[dbo].[SampleInfoCard_Sie_2003426069]`（结构核对） | 采集或展示样品补充信息的信息卡。 [复核来源](#本次复核来源) |
| `SampleInfoField`（Sampling_OP） | `[dbo].[SampleInfoField_Sie_775982042]`（结构核对） | 样品信息卡中的单项信息字段。 [复核来源](#本次复核来源) |
| `RecurringTimer`（Sampling_OP · Facet） | `[dbo].[InspectionOrderOper_943803250]`（Facet） | 管理周期采样或相关任务触发的定时配置。 [复核来源](#本次复核来源) |
| `InspectionSampleWithEXPRSample`（Sampling_OP · Facet） | `[dbo].[InspectionSampleFa_1591458715]`（Facet） | 建立内部检验样本与送外部系统检验的样品之间的关联。 [复核来源](#本次复核来源) |

## Defect

缺陷与质量措施

| 模型 | 数据库表 | 描述 |
| --- | --- | --- |
| `Failure`（DEF_MS） | `[dbo].[Failure_Siemens_Op_1949421172]` | 版本化的潜在缺陷定义，可关联上下级缺陷、质量措施及附件。 |
| `FailureChild`（DEF_MS） | `[dbo].[FailureChild_Sieme_1815082456]`（结构核对） | 从父缺陷引用子缺陷，记录子缺陷标识及版本。 |
| `FailureParent`（DEF_MS） | `[dbo].[FailureParent_Siem_1194345608]`（结构核对） | 从子缺陷引用父缺陷，记录父缺陷标识及版本。 |
| `FailureEquipmentConfigurationAssociation`（DEF_EQU_MS） | `[dbo].[FailureEquipmentCon_715773183]`（结构核对） | 潜在缺陷与工程设备配置的持久化关联。 [复核来源](#本次复核来源) |
| `DefectEquipment_FailureEquipmentConfigurationAssociation`（DEF_EQU_MS） | —（App 读取模型） | Defect Equipment 文档中的缺陷与工程设备关系模型。 对应的底层业务表为 `[dbo].[FailureEquipmentCon_715773183]`。 [复核来源](#本次复核来源) |
| `FailureMaterialAssociation`（DEF_MAT_MS） | 待核实 | 潜在缺陷与物料的持久化关联。 [待核实依据](#仍待核实) |
| `DefectMaterial_FailureMaterialAssociation`（DEF_MAT_MS） | 待核实 | Defect Material 文档中的缺陷与物料关系模型。 已确认是 App 读取模型，底层表待核实。 [待核实依据](#仍待核实) |
| `Attachment`（DEF_MS） | `[dbo].[Attachment_Siemens__264466462]`（结构核对） | 缺陷库附件，记录名称和说明，可引用文件或图标资源。 [复核来源](#本次复核来源) |
| `QualityAction`（DEF_MS） | `[dbo].[QualityAction_Sieme_826740324]`（基类存储，共享） | 缺陷相关质量措施的通用模型，记录措施内容、类型和期限。 [复核来源](#本次复核来源) |
| `GeneralQualityAction`（DEF_MS） | `[dbo].[QualityAction_Sieme_826740324]`（子类共表） | 通用质量措施，可关联缺陷并组织多个子措施。 [复核来源](#本次复核来源) |
| `DCDQualityAction`（DEF_MS） | `[dbo].[QualityAction_Sieme_826740324]`（共享） | Defect App 中的 DCD 质量措施，记录措施类型、期限和关联缺陷。 |
| `QualitySubAction`（DEF_MS） | `[dbo].[QualitySubAction_Si_970669077]` | 某项质量措施的子措施，记录执行内容及期限。 |

## Electronic Signature

电子签名

| 模型 | 数据库表 | 描述 |
| --- | --- | --- |
| `ScenarioConfiguration`（ES_MS） | `[dbo].[ScenarioConfiguratio_62915315]` | 电子签名方案的版本化定义，组织签名项并配置校验策略。 |
| `SignatureConfiguration`（ES_MS） | `[dbo].[SignatureConfigurat_617861587]` | 电子签名方案的一个签名项，规定顺序、签名人、理由及是否必须填写备注。 |
| `ScenarioInstance`（ES_SD） | `[dbo].[ScenarioInstance_Siem_5405309]` | 某个签名方案在业务执行中的运行实例，用于归集该次所需的签名。 |
| `SignatureInstance`（ES_SD） | `[dbo].[SignatureInstance__1150727676]` | 电子签名运行实例中的单条签名记录。 |
| `ESTicketInformation`（ES_SD） | `[dbo].[ESTicketInformatio_1954215276]` | 电子签名系统的票据记录，供签名请求的运行处理关联。 |

## Configuration

应用配置与生产上下文

| 模型 | 数据库表 | 描述 |
| --- | --- | --- |
| `ConfigurationAppDomain`（Configuration_RF） | `[dbo].[ConfigurationAppDom_384729938]` | 配置主题的分组，如某一功能区域或外部集成，用于组织相关配置键。 |
| `ConfigurationKey`（Configuration_RF） | `[dbo].[ConfigurationKey_S_1328015939]` | 应用域内的配置项，记录键名、类型和值，以及保护标志和多值标志。 |
| `ConfigurationKeyMultiValue`（Configuration_RF） | `[dbo].[ConfigurationKeyMu_1193826578]` | 多值配置键的下级明细，一条记录保存该键的一个可命名值。 |
| `ProductionContext`（ProductionContext_RF） | `[dbo].[ProductionContext_S_878207694]` | 用户可保存的生产任务筛选方案，按应用、模块、界面和用户保存筛选范围。 |
| `ProductionContextField`（ProductionContext_RF） | `[dbo].[ProductionContextFi_929441558]` | 生产上下文的具体筛选项，记录字段标识及实际筛选值。 |

## Signals

信号规则

| 模型 | 数据库表 | 描述 |
| --- | --- | --- |
| `SignalRule`（SGN_MS） | `[dbo].[SignalRule_Siemens_1801878985]` | 版本化的信号规则，记录信号类型、配置状态及最近运行状态。 |
| `SignalRuleConfiguration`（SGN_MS） | `[dbo].[SignalRuleConfigur_1136630605]` | 信号规则的具体配置，分别保存执行配置和界面配置。 |
| `SignalRuleTemplate`（SGN_MS） | `[dbo].[SignalRuleTemplate__142328303]` | 创建信号规则时使用的模板，提供预置内容和默认标记。 |
| `HostSignalRuleRuntimeStatus`（SGN_MS） | `[dbo].[HostSignalRuleRunt_1744676118]` | 按部署主机保存信号规则的运行状态、更新时间和最近消息。 |
| `SignalRuleExecutionHistory`（SGN_SD） | `[dbo].[SignalRuleExecutio_2040495194]` | 单条信号规则的执行历史，供追溯触发及执行记录。 |

## Equipment

设备工程与运行

| 模型 | 数据库表 | 描述 |
| --- | --- | --- |
| `EquipmentType`（EQU_MS） | `[dbo].[EquipmentType_Siemen_12677547]` | 设备配置的类型模板，可预置设备级别、属性及状态机。 |
| `EquipmentTypeProperty`（EQU_MS） | `[dbo].[EquipmentTypeProper_251537292]` | 设备类型预置的属性，保存类型、值及是否为运行属性。 |
| `EquipmentTypePropertyAttribute`（EQU_MS） | `[dbo].[EquipmentTypePrope_1607259999]` | 设备类型属性的附加特性，为可复用属性补充类型和值。 |
| `EquipmentTypeStateMachine`（EQU_MS） | `[dbo].[EquipmentTypeStateM_117284564]` | 设备类型与默认状态机的关联。 |
| `EquipmentLevel`（EQU_MS） | `[dbo].[EquipmentLevel_Sie_1829947488]` | 定义设备在工程层级中的等级，供设备类型和设备配置引用。 |
| `EquipmentConfiguration`（EQU_MS） | `[dbo].[EquipmentConfigura_2026297865]` | 设计态设备配置，记录类型、级别、属性、设备组及其状态机。 |
| `EquipmentConfigurationStateMachine`（EQU_MS） | `[dbo].[EquipmentConfigura_1508969645]` | 指定某个工程设备配置使用的状态机。 |
| `EquipmentConfigurationProperty`（EQU_MS） | `[dbo].[EquipmentConfigurat_249080114]` | 工程设备配置的属性，保存类型、值和运行属性标记。 |
| `EquipmentConfigurationPropertyAttribute`（EQU_MS） | `[dbo].[EquipmentConfigurat_357063114]` | 设备配置属性的下级特性，补充属性的元数据或附加值。 |
| `EquipmentGroupConfiguration`（EQU_MS） | `[dbo].[EquipmentGroupConf_1348866725]` | 设计态的设备组配置，可组织设备配置并维护上下级组。 |
| `MaterialBehaviorType`（PIEquipment_MS） | `[dbo].[MaterialBehaviorTy_1366853636]` | 用于设备物料处理方式的类型字典，供物料行为配置引用。 SDK 类型名为 `PIEquipment_MaterialBehaviorType`。 |
| `MaterialBehaviorConfiguration`（PIEquipment_MS · Facet） | `[dbo].[EquipmentConfigurat_705532013]`（共享） | 工程设备上的物料行为配置，定义设备按何种方式处理物料。 |
| `MaterialBehavior`（PIEquipment_OP · Facet） | `[dbo].[EquipmentFacet_Siem_712325194]`（共享） | 运行态设备的物料处理行为，用于表征设备在物料操作中的处理方式。 |
| `EquipmentGraphType`（EQU_MS） | `[dbo].[EquipmentGraphType_1953376525]` | 设备图类型字典。系统提供层级图和流向图，可扩展其他类型。 |
| `EquipmentGraphConfiguration`（EQU_MS） | `[dbo].[EquipmentGraphConfi_992118705]` | 设计设备关系图的配置，记录图类型、名称及默认图标记。 |
| `EquipmentGraphNodeConfiguration`（EQU_MS） | `[dbo].[EquipmentGraphNodeC_964944686]` | 工程设备关系图中的节点配置，可指向设备配置或设备组配置。 |
| `EquipmentGraphLinkConfiguration`（EQU_MS） | `[dbo].[EquipmentGraphLinkC_636721155]` | 工程设备图的连线配置，连接起点和终点节点并保存连线位置。 |
| `Equipment`（EQU_OP） | `[dbo].[Equipment_Siemens__2037264456]` | 运行态设备实例，关联工程配置，保存设备状态、级别、属性和分组。 |
| `EquipmentGroup`（EQU_OP） | `[dbo].[EquipmentGroup_Sie_1867483323]` | 运行态设备组，将能力相近或在路线节点可互为替代的设备组织在一起。 |
| `EquipmentStateMachine`（EQU_OP） | `[dbo].[EquipmentStateMachi_443044294]` | 某台运行设备上的状态机及其当前状态。 |
| `EquipmentAllocationPropertiesConfiguration`（EquipAllocation_MS · Facet） | `[dbo].[EquipmentConfigurat_705532013]`（共享） | 设备配置上的分配属性扩展，供流程工业的设备分配配置使用。 |
| `EquipmentAllocationProperties`（EquipAllocation_OP · Facet） | `[dbo].[EquipmentFacet_Siem_712325194]`（共享） | 运行态设备的分配属性扩展，用于描述参与分配的设备。 |
| `EquipmentAllocationTaskDefinition`（EquipAllocation_MS · Facet） | `[dbo].[TaskDefinitionFace_1176040152]`（共享） | 任务定义的设备分配扩展，配置是否从工单工序的设备需求中选择设备。 |
| `EquipmentAllocationTask`（EquipAllocation_OP · Facet） | `[dbo].[TaskFacet_Siemens__1701992305]`（Facet，共享） | 设备分配任务实例的扩展，补充工序设备需求与设备分配信息。 [复核来源](#本次复核来源) |
| `ProcessAdditionalPropertiesConfiguration`（PIEquipment_MS · Facet） | `[dbo].[EquipmentConfigurat_705532013]`（共享） | 工程设备配置的流程工业附加属性，供生成或配置运行设备时参考。 |
| `ProcessAdditionalProperties`（PIEquipment_OP · Facet） | `[dbo].[EquipmentFacet_Siem_712325194]`（共享） | 运行态设备的流程工业附加属性，扩展设备标准属性。 |
| `EquipmentProperty`（EQU_OP） | `[dbo].[EquipmentProperty__1827472024]` | 运行态设备的属性，保存当前属性值、类型及运行属性标记。 |
| `EquipmentPropertyAttribute`（EQU_OP） | `[dbo].[EquipmentPropertyA_2086649812]` | 运行设备属性的附加特性，为单个属性提供更多记录信息。 |
| `EquipmentGraphNode`（EQU_OP） | `[dbo].[EquipmentGraphNode__200408322]` | 运行态设备图的节点，可引用实际设备或运行设备组。 |
| `EquipmentGraphLink`（EQU_OP） | `[dbo].[EquipmentGraphLink_2139309559]` | 运行态设备图中两个节点之间的连接，可追溯原工程连线配置。 |
| `StorageHierarchy`（PICore_MS） | `[dbo].[StorageHierarchy_Si_965302140]`（结构核对） | 物料存储层级配置，引用设备层级图来组织各设备上的物料存放位置。 |
| `EquipmentOperationTracking`（PITnT_OP） | `[dbo].[EquipmentOperation_1454680689]` | 设备状态变更的追踪记录，包含设备、状态、人员及关联工单工序。 |
| `EquipmentOperationTrackingProperty`（PITnT_OP） | `[dbo].[EquipmentOperation_1224731610]` | 设备追踪记录所带的属性快照。 |
| `EquipmentOperationTrackingPropertyAttribute`（PITnT_OP） | `[dbo].[EquipmentOperationT_144648749]` | 设备追踪属性的附加特性，保留追踪时的特性值。 |
| `ScaleConfigurationProperties`（Scale_MS · Facet） | `[dbo].[EquipmentConfigurat_705532013]`（共享） | 设备配置的秤扩展，维护秤相关的工程属性。 |
| `ScaleRangeConfiguration`（Scale_MS） | `[dbo].[ScaleRangeConfigura_263711482]` | 工程秤量程配置，记录单位、上下限和精度。 SDK 类型名为 `Scale_ScaleRangeConfiguration`。 |
| `ScaleProperties`（Scale_OP · Facet） | `[dbo].[EquipmentFacet_Siem_712325194]`（共享） | 运行设备的秤扩展，保存实际秤设备相关属性。 |
| `ScaleRange`（Scale_OP） | `[dbo].[ScaleRange_Siemens__147131923]` | 运行秤的实际量程、计量单位和精度，可追溯工程量程配置。 SDK 类型名为 `Scale_ScaleRange`。 |

## Automation

自动化与系统互操作

| 模型 | 数据库表 | 描述 |
| --- | --- | --- |
| `AcquisitionCycle`（ATN_MS） | `[dbo].[AcquisitionCycle_Si_510088176]` | 定义外部标签值的轮询策略，包括时间间隔、启动方式及激活状态。 |
| `ActivationHistory`（ATN_MS） | `[dbo].[ActivationHistory_Si_48913717]` | 自动化配置发布的激活历史，记录范围、完成时间及处理数量。 |
| `AutomationChannel`（ATN_MS） | `[dbo].[AutomationChannel__1245206354]` | 自动化节点实例接入现场系统的通信通道，配置连接地址、重连与安全选项。 |
| `AutomationNode`（ATN_OP） | `[dbo].[AutomationNode_Sieme_81423879]` | 自动化配置激活后可运行的节点，记录来源节点类型和运行标识。 |
| `AutomationNodeType`（ATN_MS） | `[dbo].[AutomationNodeType__836042976]` | 自动化节点的可复用类型模板，统一定义节点可以提供的参数。 |
| `AutomationNodeTypeParameter`（ATN_MS） | `[dbo].[AutomationNodeType_1499804581]` | 节点类型的参数规格，配置数据类型、默认值、范围及持久化选项。 |
| `AutomationNodeInstance`（ATN_MS） | `[dbo].[AutomationNodeInst_1936729108]` | 节点类型在指定通道上的配置实例，用于绑定现场自动化对象。 |
| `AutomationNodeInstanceParameter`（ATN_MS） | `[dbo].[AutomationNodeInst_1467553229]` | 节点实例的参数配置，引用类型参数并指定具体值或外部标签。 |
| `VersionHistory`（ATN_MS · 内部） | `[dbo].[VersionHistory_Sie_1410394548]` | 自动化网关内部的逻辑版本记录，用于追踪迁移和激活完成情况。 |
| `EquipmentConfigurationToAutomationNodeInstance`（OPCUAConnect_MS） | `[dbo].[EquipmentConfigura_2122470422]` | 工程设备配置与自动化节点配置实例的 OPC UA 绑定。 |
| `EquipmentTypeToAutomationNodeType`（OPCUAConnect_MS） | `[dbo].[EquipmentTypeToAut_1351128142]`（结构核对） | 工程设备类型与自动化节点类型之间的 OPC UA 对照。 |
| `EquipmentToAutomationNode`（OPCUAConnect_OP） | `[dbo].[EquipmentToAutomat_1935242997]` | 运行设备与已激活自动化节点的 OPC UA 绑定。 |
| `MsgQueue`（IN_MSG_OP） | `[dbo].[MsgQueue_Siemens_O_1209500407]`（结构核对） | 自动化入站消息队列，记录外部系统、来源、消息类型和时间。 |
| `MsgQueueDictionary`（IN_MSG_OP） | `[dbo].[MsgQueueDictionary__475594118]`（结构核对） | 入站消息的参数键值明细，按所属消息组织。 |
| `OutMsgQueue`（IN_MSG_OP） | `[dbo].[OutMsgQueue_Siemens_177235352]`（结构核对） | 自动化出站消息队列，记录消息标识、来源、类型和发送状态。 |
| `OutMsgQueueExtended`（OPCUAHandshake_OP · Facet） | `[dbo].[OutMsgQueueFacet_Si_377075913]`（Facet） | OPC UA 握手场景的出站消息扩展，补充对应工单及工单工序标识。 [复核来源](#本次复核来源) |
| `ProcessedMessage`（IN_MSG_OP） | `[dbo].[ProcessedMessage_Si_963893160]`（结构核对） | 已经处理的自动化消息记录，为查阅处理结果提供入口。 [复核来源](#本次复核来源) |
| `ProcessedMessageArrayParameters`（IN_MSG_OP） | `[dbo].[ProcessedMessageAr_1068296490]`（结构核对） | 已处理消息所带的数组型参数。 [复核来源](#本次复核来源) |
| `ProcessedMessageParameter`（IN_MSG_OP） | `[dbo].[ProcessedMessagePar_757924480]`（结构核对） | 已处理消息的单项输出参数值。 [复核来源](#本次复核来源) |
| `AutomationMessage`（SistarDriver） | 待核实 | BRAUMAT／SISTAR 集成中保存的自动化消息，记录请求、动作和关联标识。 [待核实依据](#仍待核实) |
| `BatchStatusMapping`（SistarDriver） | 待核实 | MES 状态与 BRAUMAT／SISTAR 批次状态之间的对应。 [待核实依据](#仍待核实) |
| `SBTaskDefinition`（CT_MS · Facet） | `[dbo].[TaskDefinitionFace_1176040152]`（Facet，共享） | 用于 SIMATIC BATCH 的任务定义扩展，配置外部批次抬头。 [复核来源](#本次复核来源) |
| `SBTaskDefinitionParameter`（CT_MS · Facet） | `[dbo].[TaskDefinitionParam_702596564]`（Facet，共享） | SIMATIC BATCH 任务定义参数扩展，保存外部批次参数配置。 [复核来源](#本次复核来源) |
| `ControlTaskDefinitionMaterialMapping`（CT_MS · Facet） | `[dbo].[TaskDefinitionParam_702596564]`（Facet，共享） | 控制任务定义与外部批次的投入或产出物料之间的配置对照。 [复核来源](#本次复核来源) |
| `ControlTaskDefinitionParameterMapping`（CT_MS · Facet） | `[dbo].[TaskDefinitionParam_702596564]`（Facet，共享） | 控制任务定义的工艺参数与外部控制系统批次参数之间的配置对照。 [复核来源](#本次复核来源) |
| `TaskDefinitionParameterConstraint`（CT_MS · Facet） | `[dbo].[TaskDefinitionParam_702596564]`（Facet，共享） | 定义外部控制系统管理的批次参数的允许范围。 [复核来源](#本次复核来源) |
| `ControlSystemStatusMapping`（CT_MS） | `[dbo].[ControlSystemStatu_1023436242]` | 将 MES 状态或操作转换为外部控制系统使用的状态。 |
| `SBTask`（CT_OP · Facet） | `[dbo].[TaskFacet_Siemens__1701992305]`（Facet，共享） | 运行任务的 SIMATIC BATCH 扩展，补充对应的批次执行信息。 [复核来源](#本次复核来源) |
| `SBTaskParameter`（CT_OP · Facet） | `[dbo].[TaskParameterFacet_1677296121]`（Facet） | 运行任务参数的 SIMATIC BATCH 扩展，补充参数与外部批次的执行信息。 [复核来源](#本次复核来源) |
| `ControlTaskNotification`（CT_OP） | `[dbo].[ControlTaskNotifica_489218556]`（结构核对） | SIMATIC BATCH 任务执行产生的通知，包括动作、错误代码、消息和时间。 |
| `MasterRecipeInfo`（Read_Chn） | `[dbo].[MasterRecipeInfo_Si_974395258]`（结构核对） | SIMATIC BATCH 主配方的信息模型，供 MES 侧读取主配方抬头与数据。 [复核来源](#本次复核来源) |
| `MasterRecipeParameterInfo`（Read_Chn · Facet） | `[dbo].[MasterRecipeInfoFa_1809196833]`（Facet） | 主配方模型的参数扩展，接收外部批次系统的配方抬头参数更新。 [复核来源](#本次复核来源) |
| `FormulaCategoryInfo`（Read_Chn） | `[dbo].[FormulaCategoryInfo_231784524]`（结构核对） | 外部批次配方分类的信息集合，保留生产单元及其类别数据。 [复核来源](#本次复核来源) |
| `FormulaInfo`（Read_Chn） | `[dbo].[FormulaInfo_Siemens_155547875]`（结构核对） | MES 侧同步的 SIMATIC BATCH 配方信息，关联主配方和配方抬头。 [复核来源](#本次复核来源) |
| `FormulaParameterInfo`（Read_Chn · Facet） | `[dbo].[FormulaInfoFacet_S_1654345263]`（Facet） | 配方信息的扩展，用于保存 SIMATIC BATCH 配方抬头参数。 [复核来源](#本次复核来源) |
| `EquipmentConfigurationHistorianExt`（ProcessHistorian_MS · Facet） | 待核实 | 为流程历史数据库集成保留的工程设备配置扩展。 [待核实依据](#仍待核实) |
| `HistorianContextHistory`（ProcessHistorian_OP） | 待核实 | 记录设备分配或释放时发送至 Historian 的工单、工序和设备上下文。 [待核实依据](#仍待核实) |
| `InteroperabilityData`（PIInterop_OP） | `[dbo].[InteroperabilityDa_1288211372]` | 发往外部系统的工艺互操作数据，补充交易原因、来源单据、设备、物料和数量。 |
| `InteroperabilityDataProperty`（PIInterop_OP） | `[dbo].[InteroperabilityDat_867962300]` | 互操作数据的扩展属性，与主记录关联并保存附加的类型、单位和值。 |

## Print

标签打印

| 模型 | 数据库表 | 描述 |
| --- | --- | --- |
| `LabelPrinter`（LBM_MS） | `[dbo].[LabelPrinter_Sieme_2074202076]` | 标签打印机配置，保存打印系统、打印机标识和可用模板关联。 |
| `LabelType`（LBM_MS） | `[dbo].[LabelType_Siemens_S_242164393]` | 标签类型，组织共用的标签标记和布局模板。 |
| `LabelTag`（LBM_MS） | `[dbo].[LabelTag_Siemens_S_1896160081]` | 标签上的可替换变量定义，规定变量名、格式、类型和默认值。 |
| `LabelTemplate`（LBM_MS） | `[dbo].[LabelTemplate_Siem_1509653374]` | 标签打印模板，记录源文件、编码、变量分隔符及默认打印机。 |
| `LabelPrintHistory`（LBM_OP） | `[dbo].[LabelPrintHistory_S_743991775]` | 一次打印或重打的历史，记录当时采用的模板、标签类型和打印机。 |
| `LabelPrintHistoryTag`（LBM_OP） | `[dbo].[LabelPrintHistoryTa_877143945]` | 某次打印时标签所用的变量名及实际值。 |
| `EquipConfigLabeling`（EquipmentLabeling_MS · Facet） | `[dbo].[EquipmentConfigurat_705532013]`（共享） | 工程设备配置的标签扩展，为设备预设标签打印机。 |
| `EquipLabeling`（EquipmentLabeling_OP · Facet） | `[dbo].[EquipmentFacet_Siem_712325194]`（共享） | 运行态设备的标签扩展，记录实际关联的标签打印机。 |

## Barcode

条码规则与读取

| 模型 | 数据库表 | 描述 |
| --- | --- | --- |
| `BarcodeItemType`（BRC_MS） | `[dbo].[BarcodeItemType_Si_1766152608]`（结构核对） | 条码内容项类型，供规则片段标记所解析的数据含义。 |
| `BarcodeRule`（BRC_MS） | `[dbo].[BarcodeRule_Siemens_799252857]` | 用于识别或校验条码的规则，包含规则表达式及有序片段。 |
| `BarcodeRulePart`（BRC_MS） | `[dbo].[BarcodeRulePart_Siem_78707491]`（结构核对） | 条码规则的片段配置，可指定前后缀、匹配表达式和内容项类型。 |
| `BarcodeHistory`（BRC_OP） | `[dbo].[BarcodeHistory_Sie_1415046724]`（结构核对） | 一次条码读取的历史，记录原始条码、读取人和时间。 |
| `ValidationCheckHistory`（BRC_OP） | `[dbo].[ValidationCheckHis_1382938194]`（结构核对） | 一次条码读取应用某条规则的校验结果，记录规则、表达式和是否通过。 |

## Person

人员与人员组

| 模型 | 数据库表 | 描述 |
| --- | --- | --- |
| `Person`（PRM_MS） | `[dbo].[Person_Siemens_Sima_950534528]` | 人员主数据，记录业务标识、姓名、联系信息和人员组归属。 |
| `PersonGroup`（PRM_MS） | `[dbo].[PersonGroup_Siemens_852389223]` | 人员分组，可集中组织人员并配置组级数据隔离标签。 |
| 人员 ↔ 人员组（关联表） | `[dbo].[Person-To-PersonGro_695832532]`（外键关系） | 人员和人员组的关联表，按外键记录成员归属。 |
| `PersonSegregationTag`（PRM_MS） | `[dbo].[PersonSegregationT_1290519145]` | 直接授予某个人员的数据隔离标签关联。 |
| `PersonGroupSegregationTag`（PRM_MS） | `[dbo].[PersonGroupSegregat_119842726]` | 赋予人员组的数据隔离标签关联。 |

## Status

状态机

| 模型 | 数据库表 | 描述 |
| --- | --- | --- |
| `StateMachine`（UDM_RF） | `[dbo].[StateMachine_Sieme_1041717748]` | 描述一类业务对象生命周期的状态机，作为状态与转换的归属。 |
| `StatusDefinition`（UDM_RF） | `[dbo].[StatusDefinition_S_1570320917]` | 供创建实际状态使用的模板，预置名称、显示颜色及结果标识。 |
| `StatusTransitionDefinition`（UDM_RF） | `[dbo].[StatusTransitionDe_1804470625]` | 供创建状态转换使用的模板，预置转换动作等通用属性。 |
| `Status`（UDM_RF） | `[dbo].[Status_Siemens_Sim_2045546455]` | 某个状态机中的具体状态，记录显示属性和是否为初始状态。 |
| `StatusTransition`（UDM_RF） | `[dbo].[StatusTransition_S_1553768029]` | 同一状态机内从源状态到目标状态的允许转换，记录触发动作及事件配置。 |
| `StatusBehaviorDefinition`（UDM_RF） | `[dbo].[StatusBehaviorDefi_1505517750]` | 可关联具体状态的业务行为定义，便于对状态附加业务语义。 |
| 状态 ↔ 状态行为（关联表） | `[dbo].[StatusBehaviorDefi_1235314484]`（外键关系） | 状态和状态行为定义之间的关联表，保存行为适用的状态。 |

## Numbering & UoM

自动编号与计量单位

| 模型 | 数据库表 | 描述 |
| --- | --- | --- |
| `Counter`（UDM_RF） | `[dbo].[Counter_Siemens_Si_1221226412]` | 自动编号使用的递增计数器，可配置起始值、步长、上限、补零和重置策略。 |
| `NumberingPattern`（UDM_RF） | `[dbo].[NumberingPattern_Si_787526314]` | 为 App 公开实体的指定字段自动赋值的编号规则。 |
| `NumberingPatternEntity`（UDM_RF） | `[dbo].[NumberingPatternEn_1068548328]` | 可应用编号规则的实体标识。 |
| `NumberingPatternEntityInfo`（UDM_RF） | `[dbo].[NumberingPatternEn_1414843593]` | 编号目标的详细信息，指定 App、实体和目标属性。 |
| `NumberingPatternParameter`（UDM_RF） | `[dbo].[NumberingPatternPa_1271659276]` | 编号规则可引用的参数占位符，其值可在生成编号时提供。 |
| `NumberingPatternPart`（UDM_RF） | `[dbo].[NumberingPatternPar_971705477]` | 编号模式的一个有序片段，可使用常量、时间、计数器或参数等来源。 |
| `PrefilledRegularExpression`（UDM_RF） | `[dbo].[PrefilledRegularEx_2079796100]` | 可预先配置并在编号规则中引用的正则表达式。 |
| `CustomPart`（UDM_RF） | `[dbo].[CustomPart_Siemens__826787275]`（结构核对） | 自定义编号片段的数据来源，指定 App、实体及字段。 |
| `LinkToRevisonedEntity`（UDM_RF · 参数／关联模型） | —（参数／关联模型） | 引用有版本实体的模型，保存自然标识和版本号。 |
| `UoMDimension`（UDM_RF） | `[dbo].[UoMDimension_Siemen_723335141]` | 计量单位的物理量分类，如长度、时间或体积。 |
| `UoM`（UDM_RF） | `[dbo].[UoM_Siemens_Simati_1027974907]` | 归属于某个物理量类别的计量单位，可关联基准单位。 |
| `UoMFactor`（UDM_RF） | `[dbo].[UoMFactor_Siemens__1410949202]` | 从源单位到目标单位的换算配置，保存乘数、指数和加数等系数。 |

## Documents & Safety

文档与危险安全

| 模型 | 数据库表 | 描述 |
| --- | --- | --- |
| `Document`（DOC_MS） | `[dbo].[Document_Siemens_O_1694986282]` | 版本化文档资源，记录文件名、MIME 类型、图标或外部访问地址。 |
| `DocumentCategory`（DOC_MS） | `[dbo].[DocumentCategory_Sie_90900765]`（结构核对） | 文档分类字典，用于按业务主题组织文档。 |
| `Category`（DOC_MS） | `[dbo].[Category_Siemens_Op_278606897]`（结构核对） | 文档与分类的归属记录，指出某一份文档属于哪个分类。 |
| `DocumentEntityLink`（DOC_MS） | `[dbo].[DocumentEntityLink_1775644455]` | 将指定版本的文档关联到具体业务实体。 |
| `EntityLinkToCopyParameterType`（DOC_MS · 参数／关联模型） | —（参数／关联模型） | 复制文档关联时使用的参数模型，包含源实体和目标实体的类型及标识。 |
| `HazardAndSafetyConfiguration`（HNS_MS） | `[dbo].[HazardAndSafetyConf_445266666]` | 版本化的危险与安全配置，组织管理所需的安全声明和图示。 |
| `HazardAndSafetyPictogram`（HNS_MS） | `[dbo].[HazardAndSafetyPic_2013230192]` | 危险或安全提示图示，包含图标资源及说明。 |
| `HazardAndSafetyPictogramsOfConfiguration`（HNS_MS） | `[dbo].[HazardAndSafetyPict_620956335]` | 安全配置与图示的关联，保存显示顺序。 |
| `HazardAndSafetyStatement`（HNS_MS） | `[dbo].[HazardAndSafetyStat_453369276]`（结构核对） | 可复用的危险与安全声明文字。 |
| `HazardAndSafetyStatementsOfConfiguration`（HNS_MS） | `[dbo].[HazardAndSafetyStat_135116255]`（结构核对） | 安全配置与安全声明的关联，保存显示顺序。 |
| `ConfigurationEntityLink`（HNS_MS） | `[dbo].[ConfigurationEntit_1996524913]`（结构核对） | 把指定版本的危险与安全配置关联至实际业务实体。 |

## Foundation

平台基础数据

| 模型 | 数据库表 | 描述 |
| --- | --- | --- |
| `File`（Foundation） | `[dbo].[File]` | 平台的文件资源记录，保存文件名、类型、所属目录和内容大小等信息。 |
| `Folder`（Foundation） | `[dbo].[Folder]` | 平台的文件夹资源记录，可引用父文件夹形成目录树。 |
| `AuditTrailRecord`（Foundation） | `[dbo].[AuditTrailRecord_S_1760723435]`（结构核对） | 平台审计追踪记录，保存纳入审计的业务实体相关信息。 [复核来源](#本次复核来源) |
| `SegregationTag`（Foundation） | `[dbo].[SegregationTag_Siemen_7762168]` | 数据隔离使用的标签定义，供人员及业务实体相关配置引用。 |
| `SegregationLog`（Foundation） | `[dbo].[SegregationLog_Sie_1401820641]` | 为启用日志记录的隔离标签保存相关记录。 |
| `UserPreference`（SITUASys） | `[dbo].[UserPreference_Siem_244931680]` | 平台保存的用户偏好记录，供界面或功能恢复个人设置。 |
| `ModelEntity`（SITUASys） | `[dbo].[ModelEntity_Siemen_1667451969]` | 平台的模型实体登记记录，供系统识别已注册的模型类型。 |
| `CorrelatedEntityInfo`（Foundation · 参数／关联模型） | —（参数／关联模型） | 流程关联对象的信息模型，包含关联实体标识、执行轮次、状态和时间。 |
| `EntityAssociatedToProcessDefinitionParameterType`（Foundation · 参数／关联模型） | —（参数／关联模型） | 表达流程关联实体的参数模型，携带关联类型、自然标识和版本。 |

## Log

应用、生产历史与维护日志

| 模型 | 数据库表 | 描述 |
| --- | --- | --- |
| `LogMessageCatalog`（Foundation） | `[dbo].[LogMessageCatalog__1814468354]` | 应用日志消息目录，维护用于识别和格式化日志的消息模板。 |
| `LogMessageCatalogLanguages`（Foundation） | `[dbo].[LogMessageCatalogL_1716421261]` | 日志消息目录的语言明细，保存语言代码及对应文案。 |
| `LogMessageCatalogParameters`（Foundation） | `[dbo].[LogMessageCatalogP_1132050937]` | 日志消息模板的参数定义，用于填充运行日志中的值。 |
| `ApplicationLog`（ALG_OP） | `[dbo].[ApplicationLog_Siem_951552328]` | 运行态应用日志抬头，保存命令、来源、操作人、记录时间和关联标识。 |
| `ApplicationLogParameters`（ALG_OP） | `[dbo].[ApplicationLogParam_392457844]` | 应用日志的参数明细，保存参数名、类型和实际值。 |
| `ApplicationLogExtension`（ApplicationLogExt · Facet） | `[dbo].[ApplicationLogFacet_820101544]` | 应用日志的执行上下文扩展，补充触发动作所在的业务场景。 |
| `ProductionHistoryRecord`（ProductionHistory_OP） | `[dbo].[ProductionHistoryR_1247477467]` | 生产历史记录，保存触发动作、来源实体、操作人、命令及归档消息。 |
| `ProductionHistoryRecordUpdateDetails`（ProductionHistory_OP） | `[dbo].[ProductionHistoryR_2066796202]` | 生产历史中的字段变更明细，记录字段及变更前后的值。 |
| `ContextFields`（ProductionHistory_OP） | `[dbo].[ContextFields_Siem_1337469273]` | 生产历史中的上下文字段明细，保存字段标识、值和类型。 |
| `ContextAliasAssociationWithEntity`（ProductionHistory_MS） | `[dbo].[ContextAliasAssociat_92590254]` | 定义生产历史的上下文别名与实体之间的对应。 |
| `Rule`（ALG_MS） | `[dbo].[Rule_Siemens_Simati_820458181]`（结构核对） | 日志维护作业的规则定义，可关联计划和清理条件。 |
| `CleaningCondition`（ALG_MS） | `[dbo].[CleaningCondition_S_477219377]`（结构核对） | 日志维护规则的筛选表达式，确定该规则处理哪些日志。 |
| `CleaningCondition`（SITUASys） | `[dbo].[CleaningCondition_S_578444211]` | 平台系统数据中的维护清理条件记录，具体适用范围以系统配置为准。 |
| `Schedule`（ALG_MS） | `[dbo].[Schedule_Siemens_S_1790993127]`（结构核对） | 日志维护规则的计划定义，记录时区、重复方式及有效期。 |
| `RuleExecution`（ALG_OP） | `[dbo].[RuleExecution_Siem_1167481574]`（结构核对） | 日志维护规则的执行历史，记录处理数量、时间、结果及错误。 |

## 工单联查时常用的字段

**项目事实：** 工作簿中的 WorkOrder、WorkOrderOperation、WorkOrderUserField 均以 Id 为主键。子表中的 WorkOrder_Id 指向工单 Id。数据库外键同时包含 WorkOrder_IsDeleted 与工单表的 IsDeleted。来源为《对照表.xlsx》Sheet3 与 Sheet4。

| 模型 | 数据库表 | 描述 |
| --- | --- | --- |
| `WorkOrderOperation → WorkOrder` | `[dbo].[WorkOrderOperation__171792286]` | 工序表使用 `WorkOrder_Id` 和 `WorkOrder_IsDeleted` 关联工单。 |
| `WorkOrderUserField → WorkOrder` | `[dbo].[WorkOrderUserField__677382887]` | 工单用户字段使用 `WorkOrder_Id` 和 `WorkOrder_IsDeleted` 关联工单。 |
| `ActualMaterialMTU → WorkOrderOperationActualMaterial` | `[dbo].[ActualMaterialMTU__1871174980]` | 逻辑外键 `WorkOrderOperationActualMaterial_Id` 对应 `WorkOrderOperationA_137907620`，逻辑删除关联列对应 `WorkOrderOperationA_277071946`。 |
| `WorkOrderOperation.Status` | `[dbo].[WorkOrderOperation__171792286]` | 状态值对象在同一行中使用两列 `[StateMachineNId.Status]` 和 `[StatusNId.Status]`。方括号内的点属于物理列名。 |

## 本次复核来源

**项目事实：** 按 IMA「微信用户的知识库」中的「西门子OP2307」参考文档核对实体、继承和 Facet 所属模型，再与桌面《对照表.xlsx》的数据库列、主键和外键交叉核对。本次补入 48 条表级映射，另有 2 条 App 读取模型确认了对应的底层业务表。

Sheet3 的 E 列定位实际字段名。Sheet4 的 F 列定位外键子列，同一行的 H、I 列可核对目标表与目标列。涉及继承共表时，Sheet1 的 D 列定位已导出的具体类型。基类存储行说明已证实的共享存储，查询具体子类还需核对判别值。

| 模型 | IMA OP2307 来源 | 《对照表.xlsx》位置 | 核对依据 |
| --- | --- | --- | --- |
| `ProcessDefinitionParametersMapping` | `Siemens.SimaticIT.UAPI.MasterData.PICore_MS.MSModel.html` 的 `ProcessDefinitionParametersMapping` 条目 | Sheet3!E12774:E12776，Sheet4!F2007 | OP 定义了流程标识、版本和参数标识，扩展表外键指向设计态工序参数规格。 |
| `WorkProcessParametersMapping` | `Siemens.SimaticIT.UAPI.OperationalData.PICore_OP.OPModel.html` 的 `WorkProcessParametersMapping` 条目 | Sheet3!E22039:E22040，Sheet4!F3481 | OP 定义的流程标识和版本落在工单工序参数规格的扩展表中。 |
| `OperationalDataTemplate` | `Siemens.SimaticIT.OperationalData.UDM_OP.OPModel.html` 的 `OperationalDataTemplate` 条目，OP2307_Code_16of21.md | Sheet1!D192，Sheet3!E12260 / Sheet3!E12267:E12271，Sheet4!F1919 | 目标库确认的具体子类为 WorkOrderTemplate。OP2307_Code_16of21.md 的 UDM_OP PlainModel 明确其继承 OperationalDataTemplate。工作簿 Sheet1 的实体类型是 WorkOrderTemplate。 |
| `SearchTask` | `Siemens.OpcenterEX.FN.OperationalData.SearchTask_OP.OPModel.html` 的 `SearchTask` 条目 | Sheet3!E19234:E19237，Sheet4!F3031 | 搜索页的四项配置与 Task 外键均吻合。 |
| `MasterDataTemplate` | `Siemens.SimaticIT.MasterData.UDM_MS.MSModel.html` 的 `MasterDataTemplate` 条目，OP2307_Code_16of21.md | Sheet1!D131，Sheet3!E9715 / Sheet3!E9722:E9725，Sheet4!F1487 | 目标库确认的具体子类为 BillOfMaterialsTemplate。OP2307_Code_16of21.md 的 UDM_MS PlainModel 明确其继承 MasterDataTemplate。工作簿 Sheet1 的实体类型是 BillOfMaterialsTemplate。 |
| `CharacteristicSpecification` | `Siemens.SimaticIT.MasterData.CHR_MS.MSModel.html` 的 `CharacteristicSpecification` 条目，OP2307_Code_08of21.md | Sheet1!D65，Sheet3!E3395 / Sheet3!E3403:E3404 / Sheet3!E3406:E3408，Sheet4!F401 | 工作簿 Sheet1 命中属性型子类。OP2307_Code_08of21.md 的 CHR_MS PlainModel 与同表的各子类专属列共同确认质量特性规格的共享表。 |
| `VariableCharacteristicSpecification` | `Siemens.SimaticIT.MasterData.CHR_MS.MSModel.html` 的 `VariableCharacteristicSpecification` 条目，OP2307_Code_08of21.md | Sheet1!D65，Sheet3!E3395 / Sheet3!E3414:E3419 | 上下公差与标称值均按数量和单位两列落地。CHR_MS 的 Data Model 明确继承 CharacteristicSpecification。具体判别值待核实。 |
| `VisualCharacteristicSpecification` | `Siemens.SimaticIT.MasterData.CHR_MS.MSModel.html` 的 `VisualCharacteristicSpecification` 条目，OP2307_Code_08of21.md | Sheet1!D65，Sheet3!E3395 / Sheet3!E3420:E3423 | 草图引用、行列数和 MIME 类型均与模型字段吻合，具体判别值待核实。 |
| `CharacteristicRepresentation_ESScenario` | `Siemens.SimaticIT.MasterData.CHR_MS.MSModel.html` 的 `CharacteristicRepresentation_ESScenario` 条目 | Sheet3!E3120:E3122 | CharReprId 与电子签名场景值对象列组合可唯一识别此表。 |
| `FailureReference` | `Siemens.SimaticIT.MasterData.CHR_MS.MSModel.html` 的 `FailureReference` 条目 | Sheet3!E6794 / Sheet3!E6796，Sheet4!F1017 / Sheet4!F1019 | 两条外键分别指向质量特性规格与缺陷。 |
| `CharacteristicRepresentationAutomationNodeInstance` | `Siemens.SimaticIT.MasterData.CHR_OPCUA_MS.MSModel.html` 的 `CharacteristicRepresentationAutomationNodeInstance` 条目，OP2307_Code_02of21.md | Sheet3!E3074:E3076 / Sheet3!E3078，Sheet4!F397 | 三个自动化绑定字段和检验定义外键均吻合。OP2307_Code_02of21.md 的关联创建代码也写入这一组字段。 |
| `QualityExecutionCharacteristicRepresentation` | `Siemens.OpcenterEX.PR.MasterData.Sampling_MS.MSModel.html` 的 `QualityExecutionCharacteristicRepresentation` 条目 | Sheet3!E3320:E3326，Sheet4!F433 | 采样类型、名称、描述、数量和流程字段与检验定义外键同时吻合。 |
| `RuntimeCharacteristicRepresentationContainer` | `Siemens.SimaticIT.OperationalData.CHR_OP.OPModel.html` 的 `RuntimeCharacteristicRepresentationContainer` 条目 | Sheet3!E16463，Sheet4!F2571 | 已确认的运行检验定义通过 RuntimeChrReprContainer_Id 指向本表，容器标识 NId 与模型吻合。 |
| `RuntimeCharacteristicRepresentationAutomationNodeInstance` | `Siemens.OpcenterEX.FN.OperationalData.CHR_OPCUA_OP.OPModel.html` 的 `RuntimeCharacteristicRepresentationAutomationNodeInstance` 条目 | Sheet3!E16367:E16369 / Sheet3!E16371，Sheet4!F2581 | 三个自动化绑定字段匹配运行态检验定义外键。 |
| `InspectionAcquisitionContext` | `Siemens.SimaticIT.OperationalData.CHR_OP.OPModel.html` 的 `InspectionAcquisitionContext` 条目 | Sheet3!E7882:E7886，Sheet4!F1309 | 物料、设备和检验定义字段与样本表反向外键共同确定采集上下文表。 |
| `InspectionExecutionEngine` | `Siemens.SimaticIT.OperationalData.CHR_OP.OPModel.html` 的 `InspectionExecutionEngine` 条目 | Sheet3!E8031 / Sheet3!E8036 / Sheet3!E8038 / Sheet3!E8041 / Sheet3!E8043，Sheet4!F1223 | ActualCounter 与按件判据外键吻合。OP2307 标注该实体为 Temporary。 |
| `TimeBasedInspectionExecutionEngine` | `Siemens.SimaticIT.OperationalData.CHR_OP.OPModel.html` 的 `TimeBasedInspectionExecutionEngine` 条目 | Sheet3!E19475 / Sheet3!E19479:E19480 / Sheet3!E19488 / Sheet3!E19490，Sheet4!F3071 | 时序和定时器字段与检验判据外键吻合。OP2307 标注该实体为 Temporary。 |
| `PartBasedChrReprContainer` | `Siemens.SimaticIT.OperationalData.CHR_OP.OPModel.html` 的 `PartBasedChrReprContainer` 条目 | Sheet3!E13628，Sheet4!F343 / Sheet4!F1227 | ContainerNId 与候选序列号、检验引擎两条关系的外键共同确认。OP2307 标注该实体为 Temporary。 |
| `CandidateSerial` | `Siemens.SimaticIT.OperationalData.CHR_OP.OPModel.html` 的 `CandidateSerial` 条目 | Sheet3!E2772:E2773，Sheet4!F341 | 序列号、检验计数和指向按件检验容器的桥表吻合。 |
| `Coordinates` | `Siemens.SimaticIT.OperationalData.CHR_OP.OPModel.html` 的 `Coordinates` 条目 | Sheet3!E4172:E4174 / Sheet3!E4176，Sheet4!F573 | 坐标与注释列匹配，外键指向目视缺陷记录。 |
| `ParameterGroup` | `Siemens.OpcenterEX.PR.OperationalData.Sampling_OP.OPModel.html` 的 `ParameterGroup` 条目 | Sheet3!E13451:E13452 / Sheet3!E13458 / Sheet3!E13461，Sheet4!F2121 | 参数分组标识、节点及结果列与样品结果外键吻合。 |
| `ResultParameter` | `Siemens.OpcenterEX.PR.OperationalData.Sampling_OP.OPModel.html` 的 `ResultParameter` 条目 | Sheet3!E16052 / Sheet3!E16056:E16057 / Sheet3!E16063:E16064 / Sheet3!E16069 / Sheet3!E16071，Sheet4!F2531 / Sheet4!F2533 | 参数标识、实际值及测试限值与结果、分组两条外键吻合。 |
| `SampleInfoCard` | `Siemens.OpcenterEX.PR.OperationalData.Sampling_OP.OPModel.html` 的 `SampleInfoCard` 条目 | Sheet3!E16668:E16670 / Sheet3!E16672，Sheet4!F2629 | 信息卡标识、节点和版本与样品结果外键吻合。 |
| `SampleInfoField` | `Siemens.OpcenterEX.PR.OperationalData.Sampling_OP.OPModel.html` 的 `SampleInfoField` 条目 | Sheet3!E16733:E16734 / Sheet3!E16737:E16738 / Sheet3!E16740，Sheet4!F2641 | 信息字段标识和值与信息卡外键吻合。 |
| `RecurringTimer` | `Siemens.OpcenterEX.PR.OperationalData.Sampling_OP.OPModel.html` 的 `RecurringTimer` 条目 | Sheet3!E8430 / Sheet3!E8434:E8435，Sheet4!F1287 | 定时器标识和时间字段落在检验单工序扩展表。 |
| `InspectionSampleWithEXPRSample` | `Siemens.OpcenterEX.PR.OperationalData.Sampling_OP.OPModel.html` 的 `InspectionSampleWithEXPRSample` 条目 | Sheet3!E8588，Sheet4!F1315 | 外部样品标识落在检验样本扩展表。 |
| `FailureEquipmentConfigurationAssociation` | `Siemens.OpcenterEX.FN.MasterData.DEF_EQU_MS.MSModel.html` 的 `FailureEquipmentConfigurationAssociation` 条目 | Sheet3!E6664 / Sheet3!E6666 / Sheet3!E6668，Sheet4!F991 / Sheet4!F993 | 外键分别指向设备配置与缺陷，并保存设备配置自然标识。 |
| `Attachment` | `Siemens.OpcenterEX.FN.MasterData.DEF_MS.MSModel.html` 的 `Attachment` 条目 | Sheet3!E1554 / Sheet3!E1556:E1558，Sheet4!F157 | 文件和图标引用列唯一吻合，附件与缺陷存在桥表关系。 |
| `QualityAction` | `Siemens.OpcenterEX.FN.MasterData.DEF_MS.MSModel.html` 的 `QualityAction` 条目，OP2307_Code_02of21.md | Sheet1!D4，Sheet3!E15628 / Sheet3!E15635:E15636 / Sheet3!E15638:E15640，Sheet4!F2473 | 工作簿 Sheet1 命中 DCDQualityAction，OP2307_Code_02of21.md 的 DEF_MS PlainModel 说明 DCDQualityAction 和 GeneralQualityAction 均继承 QualityAction。 |
| `GeneralQualityAction` | `Siemens.OpcenterEX.FN.MasterData.DEF_MS.MSModel.html` 的 `GeneralQualityAction` 条目，OP2307_Code_02of21.md | Sheet1!D4，Sheet3!E15628 / Sheet3!E15635:E15636 / Sheet3!E15638:E15640，Sheet4!F2473 | 同一份 DEF_MS PlainModel 的子类未新增持久化字段，与 DCDQualityAction 共用基类表。具体判别值待核实。 |
| `EquipmentAllocationTask` | `Siemens.OpcenterEX.PR.OperationalData.EquipAllocation_OP.OPModel.html` 的 `EquipmentAllocationTask` 条目 | Sheet3!E19238，Sheet4!F3031 | 是否从工单工序设备需求选择设备的标志位落在 Task 扩展表。 |
| `OutMsgQueueExtended` | `Siemens.OpcenterEX.PR.OperationalData.OPCUAHandshake_OP.OPModel.html` 的 `OutMsgQueueExtended` 条目 | Sheet3!E13404:E13405，Sheet4!F2111 | 工单与工序标识落在出站队列的扩展表。 |
| `ProcessedMessage` | `Siemens.OpcenterEX.FN.OperationalData.IN_MSG_OP.OPModel.html` 的 `ProcessedMessage` 条目 | Sheet3!E14873:E14874，Sheet4!F2371 | 消息标识和来源字段匹配，已处理参数表外键指向该表。 |
| `ProcessedMessageArrayParameters` | `Siemens.OpcenterEX.FN.OperationalData.IN_MSG_OP.OPModel.html` 的 `ProcessedMessageArrayParameters` 条目 | Sheet3!E14888 / Sheet3!E14891，Sheet4!F2343 | 数组元素值与已处理消息参数的外键吻合。 |
| `ProcessedMessageParameter` | `Siemens.OpcenterEX.FN.OperationalData.IN_MSG_OP.OPModel.html` 的 `ProcessedMessageParameter` 条目 | Sheet3!E15031 / Sheet3!E15033，Sheet4!F2371 | 单个参数值与已处理消息的外键吻合。 |
| `SBTaskDefinition` | `Siemens.SimaticIT.UAPI.MasterData.CT_MS.MSModel.html` 的 `SBTaskDefinition` 条目 | Sheet3!E19075 / Sheet3!E19077 / Sheet3!E19080:E19081，Sheet4!F3009 | 主配方、配方、生产单元与自动建批字段落在任务定义的扩展表。 |
| `SBTaskDefinitionParameter` | `Siemens.SimaticIT.UAPI.MasterData.CT_MS.MSModel.html` 的 `SBTaskDefinitionParameter` 条目 | Sheet3!E19137，Sheet4!F3015 | IsFormula 落在任务定义参数的扩展表。 |
| `ControlTaskDefinitionMaterialMapping` | `Siemens.SimaticIT.UAPI.MasterData.CT_MS.MSModel.html` 的 `ControlTaskDefinitionMaterialMapping` 条目 | Sheet3!E19129 / Sheet3!E19133:E19134，Sheet4!F3015 | 物料名称、编码和控制参数组位于同一个任务定义参数扩展表。 |
| `ControlTaskDefinitionParameterMapping` | `Siemens.SimaticIT.UAPI.MasterData.CT_MS.MSModel.html` 的 `ControlTaskDefinitionParameterMapping` 条目 | Sheet3!E19122:E19123 / Sheet3!E19126:E19127，Sheet4!F3015 | 任务定义参数扩展表承载工艺参数映射和物料映射两组列。共表已确认，各组同名前缀字段仍须结合 Facet 逐列确认。 |
| `TaskDefinitionParameterConstraint` | `Siemens.SimaticIT.UAPI.MasterData.CT_MS.MSModel.html` 的 `TaskDefinitionParameterConstraint` 条目 | Sheet3!E19119:E19120，Sheet4!F3015 | 下限和上限字段落在任务定义参数扩展表。 |
| `SBTask` | `Siemens.SimaticIT.UAPI.OperationalData.CT_OP.OPModel.html` 的 `SBTask` 条目 | Sheet3!E19222:E19223 / Sheet3!E19225，Sheet4!F3031 | 外部批次、订单和配方标识落在 Task 扩展表。 |
| `SBTaskParameter` | `Siemens.SimaticIT.UAPI.OperationalData.CT_OP.OPModel.html` 的 `SBTaskParameter` 条目 | Sheet3!E19308 / Sheet3!E19313 / Sheet3!E19318，Sheet4!F3043 | 外部参数标识、物料编码和配方标记落在任务参数扩展表。 |
| `MasterRecipeInfo` | `Siemens.SimaticIT.UAPI.MasterData.Read_Chn.MSModel.html` 的 `MasterRecipeInfo` 条目 | Sheet3!E9801:E9805，Sheet4!F1111 | 配方数据、抬头四列与配方表的反向外键吻合。 |
| `MasterRecipeParameterInfo` | `Siemens.SimaticIT.UAPI.MasterData.Read_Chn.MSModel.html` 的 `MasterRecipeParameterInfo` 条目 | Sheet3!E9821，Sheet4!F1505 | 主配方抬头参数的二进制数据落在主配方扩展表。 |
| `FormulaCategoryInfo` | `Siemens.SimaticIT.UAPI.MasterData.Read_Chn.MSModel.html` 的 `FormulaCategoryInfo` 条目 | Sheet3!E7317:E7318 | 物理表名与生产单元、二进制分类数据两列唯一吻合。 |
| `FormulaInfo` | `Siemens.SimaticIT.UAPI.MasterData.Read_Chn.MSModel.html` 的 `FormulaInfo` 条目 | Sheet3!E7348:E7349 / Sheet3!E7351:E7352 / Sheet3!E7354，Sheet4!F1111 | 配方二进制数据、抬头列和主配方外键吻合。 |
| `FormulaParameterInfo` | `Siemens.SimaticIT.UAPI.MasterData.Read_Chn.MSModel.html` 的 `FormulaParameterInfo` 条目 | Sheet3!E7370，Sheet4!F1113 | 配方抬头参数的二进制数据落在配方扩展表。 |
| `AuditTrailRecord` | `Siemens.SimaticIT.SystemData.Foundation.html` 的 `AuditTrailRecord` 条目 | Sheet3!E1635 / Sheet3!E1638 / Sheet3!E1641 / Sheet3!E1644 / Sheet3!E1650 / Sheet3!E1653:E1654 | 审计对象、命令、签名及事务字段的组合与 Foundation 审计模型吻合。 |
| `WIForOPCUA_CharacteristicRepresentationAutomationNodeInstance` | `Siemens.OpcenterEX.FN.WorkInstruction.WIForOPCUA.QEPOMModel.html` 的 `WIForOPCUA_CharacteristicRepresentationAutomationNodeInstance` 条目，OP2307_Code_01of21.md | Sheet3!E3075:E3076 / Sheet3!E3078，Sheet4!F397 | 读取模型的三个自动化绑定字段及检验定义关联与功能块持久化模型一致。OP2307_Code_01of21.md 的 WIForOPCUA_GetAutomationNodeParametersForInspectionDefinitionHandler 使用 ProjectionQuery。 |
| `DefectEquipment_FailureEquipmentConfigurationAssociation` | `Siemens.OpcenterEX.FN.Defect.DefectEquipment.DEPOMModel.html` 的 `DefectEquipment_FailureEquipmentConfigurationAssociation` 条目，OP2307_Code_01of21.md | Sheet3!E6664 / Sheet3!E6666 / Sheet3!E6668，Sheet4!F993 | App 的 Data Model 与 OP2307_Code_01of21.md 的 ReadingModel 类均定义设备和缺陷关联。底层表由 Equipment_Id、Failure_Id 两条外键及设备标识确认。 |

## 仍待核实

**当前证据限制：** 下表为现有工作簿仍无法唯一确认物理对象的 6 条记录。

| 模型 | IMA OP2307 来源 | 待核实原因 |
| --- | --- | --- |
| `FailureMaterialAssociation` | `Siemens.OpcenterEX.FN.MasterData.DEF_MAT_MS.MSModel.html` 的 `FailureMaterialAssociation` 条目 | OP2307_Code_02of21.md 的 AssociateMaterialsToFailure 创建关系并设置 MaterialNId 与 Failure_Id。工作簿中未找到同时具备这两个字段与缺陷外键的独立对象。 |
| `DefectMaterial_FailureMaterialAssociation` | `Siemens.OpcenterEX.FN.Defect.DefectMaterial.DMPOMModel.html` 的 `DefectMaterial_FailureMaterialAssociation` 条目 | OP2307_Code_01of21.md 的 DefectMaterial_GetMaterialsLinkToFailureHandler 使用 ProjectionQuery。App 读取模型身份已确认，底层 FailureMaterialAssociation 的物理对象待核实。 |
| `AutomationMessage` | `Siemens.OpcenterEX.PR.OperationalData.SistarDriver.OPModel.html` 的 `AutomationMessage` 条目 | 文档有消息持久化定义。工作簿未命中实体类型，数据库清单和列结构中未找到 MessageRequestId、AutomationIdentifier 等特征列。 |
| `BatchStatusMapping` | `Siemens.OpcenterEX.PR.OperationalData.SistarDriver.OPModel.html` 的 `BatchStatusMapping` 条目 | 文档定义了 MES 状态与外部批次状态的对应。工作簿未命中实体类型与 BatchStatus 等特征列。 |
| `EquipmentConfigurationHistorianExt` | `Siemens.OpcenterEX.MasterData.ProcessHistorian_MS.MSModel.html` 的 `EquipmentConfigurationHistorianExt` 条目 | 文档将此 Facet 标记为 For future use。工作簿中的设备配置扩展表缺少 HistorianId 与 HistorianRelevant 两列的对应。 |
| `HistorianContextHistory` | `Siemens.OpcenterEX.OperationalData.ProcessHistorian_OP.OPModel.html` 的 `HistorianContextHistory` 条目 | 文档标记为 For future use。工作簿未命中实体类型或同时包含 HistorianId、SendingType 的业务表。 |

## 核对依据

- 《OP系统模型》各业务分组。保留项目原有模型；按导出工作簿复核 MaterialLotProperty 的物理表名，将原稿合列的 BillOfMaterialsTemplate 与 MasterDataTemplate 拆分。
- 《对照表.xlsx》Sheet1 为数据库表与完整模型类型关系，Sheet3 为数据库列及主键，Sheet4 为外键。基础文件表、共享扩展表及关联表均沿用目标库实际表名。
- IMA「微信用户的知识库」中 OP2307 的功能块模型参考。按模型列中的功能块名称查找对应 RFModel、MSModel、OPModel 和系统数据模型的 Data Model 章节。
- 《Opcenter Execution Foundation 2307.0001 Development and Configuration Guide》§2.1.3.3.2 用于核对 Facet 的持久化组织方式。《Opcenter Execution Foundation 用户手册》「导出数据包描述」说明 Index.csv 中的 EntityType 与 EntityTable 可用于补证。
- Opcenter.Sdk 的实体源码、XML 注释及 ReferenceData、MasterData、OperationalData 盘点文档。表级结果按数据库资料复核，物理名称以数据库导出为依据。
