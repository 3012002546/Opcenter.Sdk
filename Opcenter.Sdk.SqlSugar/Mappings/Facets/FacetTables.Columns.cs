using Opcenter.Sdk.Librarys.ALG_OP.Entities;
using Opcenter.Sdk.Librarys.CHR_OP.Entities;
using Opcenter.Sdk.Librarys.EQU_MS.Entities;
using Opcenter.Sdk.Librarys.EQU_OP.Entities;
using Opcenter.Sdk.Librarys.IN_MSG_OP.Entities;
using Opcenter.Sdk.Librarys.MAT_MS.Entities;
using Opcenter.Sdk.Librarys.MAT_OP.Entities;
using Opcenter.Sdk.Librarys.PICore_MS.Entities;
using Opcenter.Sdk.Librarys.PICore_OP.Entities;
using Opcenter.Sdk.Librarys.Read_Chn.Entities;
using Opcenter.Sdk.Librarys.TSK_MS.Entities;
using Opcenter.Sdk.Librarys.TSK_OP.Entities;
using Opcenter.Sdk.Librarys.UDM_MS.Entities;
using Opcenter.Sdk.Librarys.UDM_OP.Entities;
using Task = Opcenter.Sdk.Librarys.TSK_OP.Entities.Task;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal static partial class FacetTables
{
    // EXPR Sheet3 and Sheet4. Each pair is ordered as parent Id, parent IsDeleted.
    private static Table[] GetTables() => new[]
    {
        For<ActualMaterialMTU, ActualMaterialMTUFacet>("dbo.ActualMaterialMTUFa_856721504",
            "ActualMaterialMTU_Id", "ActualMaterialMTU_IsDeleted"),
        For<ApplicationLog, ApplicationLogFacet>("dbo.ApplicationLogFacet_820101544",
            "ApplicationLog_Id", "ApplicationLog_IsDeleted"),
        For<BillOfMaterials, BillOfMaterialsFacet>("dbo.BillOfMaterialsFac_1346149460",
            "BillOfMaterials_Id", "BillOfMaterials_IsDeleted"),
        For<BillOfMaterialsItem, BillOfMaterialsItemFacet>("dbo.BillOfMaterialsIte_1111824710",
            "BillOfMaterialsItem_Id", "BillOfMaterialsItem_IsDeleted"),
        For<Equipment, EquipmentFacet>("dbo.EquipmentFacet_Siem_712325194",
            "Equipment_Id", "Equipment_IsDeleted"),
        For<EquipmentConfiguration, EquipmentConfigurationFacet>("dbo.EquipmentConfigurat_705532013",
            "EquipmentConfiguration_Id", "EquipmentConfigura_1094855428"),
        For<FormulaInfo, FormulaInfoFacet>("dbo.FormulaInfoFacet_S_1654345263",
            "FormulaInfo_Id", "FormulaInfo_IsDeleted"),
        For<InspectionOrderOperation, InspectionOrderOperationFacet>("dbo.InspectionOrderOper_943803250",
            "InspectionOrderOperation_Id", "InspectionOrderOpe_1688816028"),
        For<InspectionSample, InspectionSampleFacet>("dbo.InspectionSampleFa_1591458715",
            "InspectionSample_Id", "InspectionSample_IsDeleted"),
        For<MasterRecipeInfo, MasterRecipeInfoFacet>("dbo.MasterRecipeInfoFa_1809196833",
            "MasterRecipeInfo_Id", "MasterRecipeInfo_IsDeleted"),
        For<Material, MaterialFacet>("dbo.MaterialFacet_Siem_2004883028",
            "Material_Id", "Material_IsDeleted"),
        For<MaterialLot, MaterialLotFacet>("dbo.MaterialLotFacet_S_1543842550",
            "MaterialLot_Id", "MaterialLot_IsDeleted"),
        For<MaterialProperty, MaterialPropertyFacet>("dbo.MaterialPropertyFac_210832078",
            "MaterialProperty_Id", "MaterialProperty_IsDeleted"),
        For<MaterialTrackingUnitAggregate, MaterialTrackingUnitAggregateFacet>("dbo.MaterialTrackingUnit_70954699",
            "MaterialTrackingUni_412187045", "MaterialTrackingUn_1989605691"),
        For<MaterialTrackingUnitAggregateTemplate, MaterialTrackingUnitAggregateTemplateFacet>("dbo.MaterialTrackingUnit_50004390",
            "MaterialTrackingUni_694024800", "MaterialTrackingUni_648533271"),
        For<OperationMaterialSpecification, OperationMaterialSpecificationFacet>("dbo.OperationMaterialSp_703383387",
            "OperationMaterialS_1843701145", "OperationMaterialS_1785683312"),
        For<OperationParameterSpecification, OperationParameterSpecificationFacet>("dbo.OperationParameter_2018126084",
            "OperationParameterS_529068064", "OperationParameterS_740986943"),
        For<OutMsgQueue, OutMsgQueueFacet>("dbo.OutMsgQueueFacet_Si_377075913",
            "OutMsgQueue_Id", "OutMsgQueue_IsDeleted"),
        For<Task, TaskFacet>("dbo.TaskFacet_Siemens__1701992305",
            "Task_Id", "Task_IsDeleted"),
        For<TaskDefinition, TaskDefinitionFacet>("dbo.TaskDefinitionFace_1176040152",
            "TaskDefinition_Id", "TaskDefinition_IsDeleted"),
        For<TaskDefinitionParameter, TaskDefinitionParameterFacet>("dbo.TaskDefinitionParam_702596564",
            "TaskDefinitionParameter_Id", "TaskDefinitionParam_632098806"),
        For<TaskParameter, TaskParameterFacet>("dbo.TaskParameterFacet_1677296121",
            "TaskParameter_Id", "TaskParameter_IsDeleted"),
        For<WorkMasterOperation, WorkMasterOperationFacet>("dbo.WorkMasterOperatio_1232694174",
            "WorkMasterOperation_Id", "WorkMasterOperation_IsDeleted"),
        For<WorkOrder, WorkOrderFacet>("dbo.WorkOrderFacet_Siem_649674359",
            "WorkOrder_Id", "WorkOrder_IsDeleted"),
        For<WorkOrderOperation, WorkOrderOperationFacet>("dbo.WorkOrderOperation_1396136903",
            "WorkOrderOperation_Id", "WorkOrderOperation_IsDeleted"),
        For<WorkOrderOperationMaterialRequirement, WorkOrderOperationMaterialRequirementFacet>("dbo.WorkOrderOperation_1711901002",
            "WorkOrderOperation_1198099144", "WorkOrderOperationM_977314239"),
        For<WorkOrderOperationParameterSpecification, WorkOrderOperationParameterSpecificationFacet>("dbo.WorkOrderOperationP_667639651",
            "WorkOrderOperation_1575235812", "WorkOrderOperation_2144593416")
    };
}
