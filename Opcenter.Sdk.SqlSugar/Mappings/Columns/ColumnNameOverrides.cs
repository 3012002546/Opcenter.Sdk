using Attachment = Opcenter.Sdk.Librarys.DEF_MS.Entities.Attachment;
using AutomationNodeInstanceParameter = Opcenter.Sdk.Librarys.ATN_MS.Entities.AutomationNodeInstanceParameter;
using CharacteristicFailureAssociation = Opcenter.Sdk.Librarys.CHR_MS.Entities.CharacteristicFailureAssociation;
using CharacteristicRepresentation_ESScenario = Opcenter.Sdk.Librarys.CHR_MS.Entities.CharacteristicRepresentation_ESScenario;
using CharacteristicRepresentationReferencedEquipment = Opcenter.Sdk.Librarys.CHR_MS.Entities.CharacteristicRepresentationReferencedEquipment;
using CharacteristicRepresentationReferencedMaterial = Opcenter.Sdk.Librarys.CHR_MS.Entities.CharacteristicRepresentationReferencedMaterial;
using ConfigurationKey = Opcenter.Sdk.Librarys.Configuration_RF.Entities.ConfigurationKey;
using Document = Opcenter.Sdk.Librarys.DOC_MS.Entities.Document;
using EquipmentConfigurationProperty = Opcenter.Sdk.Librarys.EQU_MS.Entities.EquipmentConfigurationProperty;
using EquipmentConfigurationPropertyAttribute = Opcenter.Sdk.Librarys.EQU_MS.Entities.EquipmentConfigurationPropertyAttribute;
using EquipmentConfigurationStateMachine = Opcenter.Sdk.Librarys.EQU_MS.Entities.EquipmentConfigurationStateMachine;
using EquipmentConfigurationToAutomationNodeInstance = Opcenter.Sdk.Librarys.OPCUAConnect_MS.Entities.EquipmentConfigurationToAutomationNodeInstance;
using EquipmentGraphLink = Opcenter.Sdk.Librarys.EQU_OP.Entities.EquipmentGraphLink;
using EquipmentGraphNode = Opcenter.Sdk.Librarys.EQU_OP.Entities.EquipmentGraphNode;
using EquipmentGraphNodeConfiguration = Opcenter.Sdk.Librarys.EQU_MS.Entities.EquipmentGraphNodeConfiguration;
using EquipmentTypePropertyAttribute = Opcenter.Sdk.Librarys.EQU_MS.Entities.EquipmentTypePropertyAttribute;
using FailureReference = Opcenter.Sdk.Librarys.CHR_MS.Entities.FailureReference;
using HazardAndSafetyPictogram = Opcenter.Sdk.Librarys.HNS_MS.Entities.HazardAndSafetyPictogram;
using InspectionAcquisitionContext = Opcenter.Sdk.Librarys.CHR_OP.Entities.InspectionAcquisitionContext;
using InspectionExecutionEngine = Opcenter.Sdk.Librarys.CHR_OP.Entities.InspectionExecutionEngine;
using InspectionOrderOperation = Opcenter.Sdk.Librarys.CHR_OP.Entities.InspectionOrderOperation;
using InspectionOrderOperationWorkProcess = Opcenter.Sdk.Librarys.CHR_OP.Entities.InspectionOrderOperationWorkProcess;
using InspectionSample = Opcenter.Sdk.Librarys.CHR_OP.Entities.InspectionSample;
using InteroperabilityData = Opcenter.Sdk.Librarys.PIInterop_OP.Entities.InteroperabilityData;
using InteroperabilityDataProperty = Opcenter.Sdk.Librarys.PIInterop_OP.Entities.InteroperabilityDataProperty;
using LabelPrintHistory = Opcenter.Sdk.Librarys.LBM_OP.Entities.LabelPrintHistory;
using LabelTemplate = Opcenter.Sdk.Librarys.LBM_MS.Entities.LabelTemplate;
using MaterialTrackingUnit = Opcenter.Sdk.Librarys.MAT_OP.Entities.MaterialTrackingUnit;
using MaterialTrackingUnitAggregate = Opcenter.Sdk.Librarys.MAT_OP.Entities.MaterialTrackingUnitAggregate;
using MaterialTrackingUnitAggregateProperty = Opcenter.Sdk.Librarys.MAT_OP.Entities.MaterialTrackingUnitAggregateProperty;
using MaterialTrackingUnitAggregateTemplateProperty = Opcenter.Sdk.Librarys.MAT_OP.Entities.MaterialTrackingUnitAggregateTemplateProperty;
using MaterialTrackingUnitProperty = Opcenter.Sdk.Librarys.MAT_OP.Entities.MaterialTrackingUnitProperty;
using MaterialTrackingUnitTemplateProperty = Opcenter.Sdk.Librarys.MAT_OP.Entities.MaterialTrackingUnitTemplateProperty;
using MTUOperationTracking = Opcenter.Sdk.Librarys.PITnT_OP.Entities.MTUOperationTracking;
using MTUOperationTrackingProperty = Opcenter.Sdk.Librarys.PITnT_OP.Entities.MTUOperationTrackingProperty;
using MTUTrackingInconsistency = Opcenter.Sdk.Librarys.PITnT_OP.Entities.MTUTrackingInconsistency;
using NumberingPatternEntityInfo = Opcenter.Sdk.Librarys.UDM_RF.Entities.NumberingPatternEntityInfo;
using NumberingPatternParameter = Opcenter.Sdk.Librarys.UDM_RF.Entities.NumberingPatternParameter;
using Opcenter.Sdk.Librarys.PICore_OP.Entities;
using OperationalDataTemplateUserField = Opcenter.Sdk.Librarys.UDM_OP.Entities.OperationalDataTemplateUserField;
using Person = Opcenter.Sdk.Librarys.PRM_MS.Entities.Person;
using ProcessContextDefinitionUserField = Opcenter.Sdk.Librarys.BPF_MS.Entities.ProcessContextDefinitionUserField;
using RuntimeCharacteristicRepresentation = Opcenter.Sdk.Librarys.CHR_OP.Entities.RuntimeCharacteristicRepresentation;
using ScenarioConfiguration = Opcenter.Sdk.Librarys.ES_MS.Entities.ScenarioConfiguration;
using ScenarioConfigurationValue = Opcenter.Sdk.Librarys.ES_MS.Reading.ScenarioConfigurationValueType_Siemens_SimaticIT_MasterData_ES_MS_MSModel_Types;
using SignatureConfiguration = Opcenter.Sdk.Librarys.ES_MS.Entities.SignatureConfiguration;
using StorageHierarchy = Opcenter.Sdk.Librarys.PICore_MS.Entities.StorageHierarchy;
using TaskContextDefinitionUserField = Opcenter.Sdk.Librarys.TSK_MS.Entities.TaskContextDefinitionUserField;
using TimeBasedInspectionExecutionEngine = Opcenter.Sdk.Librarys.CHR_OP.Entities.TimeBasedInspectionExecutionEngine;
using WorkInstruction = Opcenter.Sdk.Librarys.WI_OP.Entities.WorkInstruction;
using WorkInstructionDefinitionParameter = Opcenter.Sdk.Librarys.WI_MS.Entities.WorkInstructionDefinitionParameter;
using WorkInstructionStep = Opcenter.Sdk.Librarys.WI_OP.Entities.WorkInstructionStep;
using WorkInstructionStepItemLimit = Opcenter.Sdk.Librarys.WI_OP.Entities.WorkInstructionStepItemLimit;
using WorkInstructionTemplateParameter = Opcenter.Sdk.Librarys.WI_MS.Entities.WorkInstructionTemplateParameter;
using CandidateSerialContainerLink = Opcenter.Sdk.SqlSugar.Mappings.CHR_OPMappings.CandidateSerialContainerLink;
using EquipmentConfigurationGroupLink = Opcenter.Sdk.SqlSugar.Mappings.EQU_MSMappings.EquipmentConfigurationGroupLink;
using InspectionEngineContainerLink = Opcenter.Sdk.SqlSugar.Mappings.CHR_OPMappings.InspectionEngineContainerLink;
using ProcessDefinitionContextLink = Opcenter.Sdk.SqlSugar.Mappings.BPF_MSMappings.ProcessDefinitionContextLink;
using StatusBehaviorStatusLink = Opcenter.Sdk.SqlSugar.Mappings.UDM_RFMappings.StatusBehaviorStatusLink;
using TaskDefinitionContextLink = Opcenter.Sdk.SqlSugar.Mappings.TSK_MSMappings.TaskDefinitionContextLink;
using TimeBasedInspectionContainerLink = Opcenter.Sdk.SqlSugar.Mappings.CHR_OPMappings.TimeBasedInspectionContainerLink;

namespace Opcenter.Sdk.SqlSugar.Mappings.Columns;

/// <summary>
/// Stores physical column names that differ from their Opcenter property paths.
/// </summary>
internal static class ColumnNameOverrides
{
    // EXPR schema export, Sheet3 rows 696–697, 10499–10500, and 21989–21992.
    private static readonly IReadOnlyDictionary<(Type Entity, string PropertyPath), string> PhysicalNames =
        new Dictionary<(Type, string), string>
        {
            [(typeof(ActualMaterialMTU), nameof(ActualMaterialMTU.WorkOrderOperationActualMaterial_Id))] =
                "WorkOrderOperationA_137907620",
            [(typeof(ActualMaterialMTU), nameof(ActualMaterialMTU.WorkOrderOperationActualMaterial_IsDeleted))] =
                "WorkOrderOperationA_277071946",
            [(typeof(MaterialRequirementMTU), nameof(MaterialRequirementMTU.WorkOrderOperationMaterialRequirement_Id))] =
                "WorkOrderOperation_1198099144",
            [(typeof(MaterialRequirementMTU), nameof(MaterialRequirementMTU.WorkOrderOperationMaterialRequirement_IsDeleted))] =
                "WorkOrderOperationM_977314239",
            [(typeof(WorkOrderOperationInspectionRequirement), nameof(WorkOrderOperationInspectionRequirement.CharacteristicRepresentationNId))] =
                "CharacteristicRepre_139989535",
            [(typeof(WorkOrderOperationInspectionRequirement), nameof(WorkOrderOperationInspectionRequirement.CharacteristicRepresentationRevision))] =
                "CharacteristicRepr_1198744929",
            [(typeof(WorkOrderOperationInspectionRequirement), nameof(WorkOrderOperationInspectionRequirement.WorkOrderOperationMaterialRequirement_Id))] =
                "WorkOrderOperation_1198099144",
            [(typeof(WorkOrderOperationInspectionRequirement), nameof(WorkOrderOperationInspectionRequirement.WorkOrderOperationMaterialRequirement_IsDeleted))] =
                "WorkOrderOperationM_977314239",

            // ATN_MS
            [(typeof(AutomationNodeInstanceParameter), nameof(AutomationNodeInstanceParameter.AutomationNodeInstance_IsDeleted))] = "AutomationNodeInst_1413902410",
            [(typeof(AutomationNodeInstanceParameter), nameof(AutomationNodeInstanceParameter.AutomationNodeTypeParameter_Id))] = "AutomationNodeType_1609446428",
            [(typeof(AutomationNodeInstanceParameter), nameof(AutomationNodeInstanceParameter.AutomationNodeTypeParameter_IsDeleted))] = "AutomationNodeType_1811755781",

            // BPF_MS
            [(typeof(ProcessDefinitionContextLink), nameof(ProcessDefinitionContextLink.ProcessContextDefinition_IsDeleted))] =
                "ProcessContextDefin_156915182",
            [(typeof(ProcessContextDefinitionUserField), nameof(ProcessContextDefinitionUserField.ProcessContextDefinition_IsDeleted))] = "ProcessContextDefin_156915182",

            // CHR_MS
            [(typeof(CharacteristicFailureAssociation), nameof(CharacteristicFailureAssociation.CharacteristicSpecification_IsDeleted))] = "CharacteristicSpecif_28348130",
            [(typeof(CharacteristicRepresentation_ESScenario), $"{nameof(CharacteristicRepresentation_ESScenario.ScenarioConfiguration)}.{nameof(ScenarioConfigurationValue.ActionLabel)}")] = "ActionLabel_Scenari_445603372",
            [(typeof(FailureReference), nameof(FailureReference.CharacteristicSpecification_Id))] = "CharacteristicSpeci_176445209",
            [(typeof(FailureReference), nameof(FailureReference.CharacteristicSpecification_IsDeleted))] = "CharacteristicSpecif_28348130",
            [(typeof(CharacteristicFailureAssociation), nameof(CharacteristicFailureAssociation.CharacteristicSpecification_Id))] = "CharacteristicSpeci_176445209",
            [(typeof(CharacteristicRepresentationReferencedEquipment), nameof(CharacteristicRepresentationReferencedEquipment.CharacteristicRepresentation_Id))] = "CharacteristicRepr_1228014160",
            [(typeof(CharacteristicRepresentationReferencedMaterial), nameof(CharacteristicRepresentationReferencedMaterial.CharacteristicRepresentation_Id))] = "CharacteristicRepr_1228014160",

            // CHR_OP
            [(typeof(CandidateSerialContainerLink), nameof(CandidateSerialContainerLink.PartBasedChrReprContainer_IsDeleted))] =
                "PartBasedChrReprCo_1360481504",
            [(typeof(InspectionEngineContainerLink), nameof(InspectionEngineContainerLink.InspectionExecutionEngine_IsDeleted))] =
                "InspectionExecutio_1234704094",
            [(typeof(InspectionEngineContainerLink), nameof(InspectionEngineContainerLink.PartBasedChrReprContainer_IsDeleted))] =
                "PartBasedChrReprCo_1360481504",
            [(typeof(TimeBasedInspectionContainerLink), nameof(TimeBasedInspectionContainerLink.PartBasedChrReprContainer_IsDeleted))] =
                "PartBasedChrReprCo_1360481504",
            [(typeof(TimeBasedInspectionContainerLink), nameof(TimeBasedInspectionContainerLink.TimeBasedInspectionExecutionEngine_Id))] =
                "TimeBasedInspectio_1593511973",
            [(typeof(TimeBasedInspectionContainerLink), nameof(TimeBasedInspectionContainerLink.TimeBasedInspectionExecutionEngine_IsDeleted))] =
                "TimeBasedInspection_464652308",
            [(typeof(InspectionAcquisitionContext), nameof(InspectionAcquisitionContext.CharacteristicRepresentationNId))] = "CharacteristicRepre_139989535",
            [(typeof(InspectionAcquisitionContext), nameof(InspectionAcquisitionContext.RuntimeCharacteristicRepresentationNId))] = "RuntimeCharacterist_749354995",
            [(typeof(InspectionExecutionEngine), nameof(InspectionExecutionEngine.CharacteristicRepresentationFrequency))] = "CharacteristicRepr_1445971094",
            [(typeof(InspectionExecutionEngine), nameof(InspectionExecutionEngine.CharacteristicRepresentationFrequencyValue))] = "CharacteristicRepre_776908607",
            [(typeof(InspectionExecutionEngine), nameof(InspectionExecutionEngine.CharacteristicRepresentationNId))] = "CharacteristicRepre_139989535",
            [(typeof(InspectionExecutionEngine), nameof(InspectionExecutionEngine.CharacteristicRepresentationRevision))] = "CharacteristicRepr_1198744929",
            [(typeof(InspectionExecutionEngine), nameof(InspectionExecutionEngine.CharacteristicRepresentationRuntimeNumber))] = "CharacteristicRepr_1013140084",
            [(typeof(InspectionExecutionEngine), nameof(InspectionExecutionEngine.InspectionExecutionCriteria_Id))] = "InspectionExecution_138937440",
            [(typeof(InspectionExecutionEngine), nameof(InspectionExecutionEngine.InspectionExecutionCriteria_IsDeleted))] = "InspectionExecution_555594160",
            [(typeof(InspectionSample), nameof(InspectionSample.InspectionAcquisitionContext_IsDeleted))] = "InspectionAcquisit_1632630579",
            [(typeof(RuntimeCharacteristicRepresentation), nameof(RuntimeCharacteristicRepresentation.RuntimeChrReprContainer_IsDeleted))] = "RuntimeChrReprCont_1611515458",
            [(typeof(RuntimeCharacteristicRepresentation), $"{nameof(RuntimeCharacteristicRepresentation.ScenarioConfiguration)}.{nameof(ScenarioConfigurationValue.ActionLabel)}")] = "ActionLabel_Scenari_445603372",
            [(typeof(TimeBasedInspectionExecutionEngine), nameof(TimeBasedInspectionExecutionEngine.CharacteristicRepresentationFrequency))] = "CharacteristicRepr_1445971094",
            [(typeof(TimeBasedInspectionExecutionEngine), nameof(TimeBasedInspectionExecutionEngine.CharacteristicRepresentationFrequencyValue))] = "CharacteristicRepre_776908607",
            [(typeof(TimeBasedInspectionExecutionEngine), nameof(TimeBasedInspectionExecutionEngine.CharacteristicRepresentationNId))] = "CharacteristicRepre_139989535",
            [(typeof(TimeBasedInspectionExecutionEngine), nameof(TimeBasedInspectionExecutionEngine.CharacteristicRepresentationRevision))] = "CharacteristicRepr_1198744929",
            [(typeof(TimeBasedInspectionExecutionEngine), nameof(TimeBasedInspectionExecutionEngine.MandatoryInspectionWarningValue))] = "MandatoryInspection_643555723",
            [(typeof(TimeBasedInspectionExecutionEngine), nameof(TimeBasedInspectionExecutionEngine.TimeBasedInspectionExecutionCriteria_Id))] = "TimeBasedInspectio_2085175551",
            [(typeof(TimeBasedInspectionExecutionEngine), nameof(TimeBasedInspectionExecutionEngine.TimeBasedInspectionExecutionCriteria_IsDeleted))] = "TimeBasedInspection_899176184",
            [(typeof(InspectionOrderOperation), nameof(InspectionOrderOperation.RuntimeCharacteristicRepresentationContainerNId))] = "RuntimeCharacterist_445859809",
            [(typeof(InspectionOrderOperationWorkProcess), nameof(InspectionOrderOperationWorkProcess.RuntimeCharacteristicRepresentationContainerNId))] = "RuntimeCharacterist_445859809",
            [(typeof(InspectionSample), nameof(InspectionSample.InspectionAcquisitionContext_Id))] = "InspectionAcquisit_1042894776",
            [(typeof(InspectionSample), nameof(InspectionSample.MasterSketch_Id_Id))] = "Id.MasterSketch",
            [(typeof(InspectionSample), nameof(InspectionSample.Sketch_Id_Id))] = "Id.Sketch",

            // Configuration_RF
            [(typeof(ConfigurationKey), nameof(ConfigurationKey.ConfigurationAppDomain_IsDeleted))] = "ConfigurationAppDom_452515054",

            // DEF_MS
            [(typeof(Attachment), nameof(Attachment.FileAttachment_Id_Id))] = "Id.FileAttachment",
            [(typeof(Attachment), nameof(Attachment.IconAttachment_Id_Id))] = "Id.IconAttachment",

            // DOC_MS
            [(typeof(Document), nameof(Document.Icon_Id_Id))] = "Id.Icon",
            [(typeof(Document), nameof(Document.LocalFile_Id_Id))] = "Id.LocalFile",

            // EQU_MS
            [(typeof(EquipmentConfigurationGroupLink), nameof(EquipmentConfigurationGroupLink.EquipmentConfiguration_IsDeleted))] =
                "EquipmentConfigura_1094855428",
            [(typeof(EquipmentConfigurationGroupLink), nameof(EquipmentConfigurationGroupLink.EquipmentGroupConfiguration_Id))] =
                "EquipmentGroupConf_1118171532",
            [(typeof(EquipmentConfigurationGroupLink), nameof(EquipmentConfigurationGroupLink.EquipmentGroupConfiguration_IsDeleted))] =
                "EquipmentGroupConf_1004021465",
            [(typeof(EquipmentConfigurationProperty), nameof(EquipmentConfigurationProperty.EquipmentConfiguration_IsDeleted))] = "EquipmentConfigura_1094855428",
            [(typeof(EquipmentConfigurationPropertyAttribute), nameof(EquipmentConfigurationPropertyAttribute.EquipmentConfigurationProperty_Id))] = "EquipmentConfigura_1040664026",
            [(typeof(EquipmentConfigurationPropertyAttribute), nameof(EquipmentConfigurationPropertyAttribute.EquipmentConfigurationProperty_IsDeleted))] = "EquipmentConfigurat_712015186",
            [(typeof(EquipmentConfigurationStateMachine), nameof(EquipmentConfigurationStateMachine.EquipmentConfiguration_IsDeleted))] = "EquipmentConfigura_1094855428",
            [(typeof(EquipmentGraphNodeConfiguration), nameof(EquipmentGraphNodeConfiguration.EquipmentGraphConfiguration_Id))] = "EquipmentGraphConf_1875159194",
            [(typeof(EquipmentGraphNodeConfiguration), nameof(EquipmentGraphNodeConfiguration.EquipmentGraphConfiguration_IsDeleted))] = "EquipmentGraphConf_1461969908",
            [(typeof(EquipmentGraphNodeConfiguration), nameof(EquipmentGraphNodeConfiguration.EquipmentGroupConfigurationNId))] = "EquipmentGroupConf_1324500711",
            [(typeof(EquipmentTypePropertyAttribute), nameof(EquipmentTypePropertyAttribute.EquipmentTypeProperty_IsDeleted))] = "EquipmentTypeProper_807199730",

            // EQU_OP
            [(typeof(EquipmentGraphLink), nameof(EquipmentGraphLink.EquipmentGraphLinkConfigurationId))] = "EquipmentGraphLink_1333159119",
            [(typeof(EquipmentGraphNode), nameof(EquipmentGraphNode.EquipmentGraphConfigurationNId))] = "EquipmentGraphConfi_437453656",
            [(typeof(EquipmentGraphNode), nameof(EquipmentGraphNode.EquipmentGraphNodeConfigurationId))] = "EquipmentGraphNode_1885388760",

            // ES_MS
            [(typeof(ScenarioConfiguration), nameof(ScenarioConfiguration.MultipleSignaturesFromSameUser))] = "MultipleSignaturesF_140784716",
            [(typeof(SignatureConfiguration), nameof(SignatureConfiguration.ScenarioConfiguration_IsDeleted))] = "ScenarioConfigurat_1410393954",

            // HNS_MS
            [(typeof(HazardAndSafetyPictogram), nameof(HazardAndSafetyPictogram.Icon_Id_Id))] = "Id.Icon",

            // LBM_MS
            [(typeof(LabelTemplate), nameof(LabelTemplate.SourceFile_Id_Id))] = "Id.SourceFile",

            // LBM_OP
            [(typeof(LabelPrintHistory), nameof(LabelPrintHistory.LabelPrinterLabelingSystemInformation))] = "LabelPrinterLabelin_787425182",
            [(typeof(LabelPrintHistory), nameof(LabelPrintHistory.LabelTemplateFormattingCulture))] = "LabelTemplateFormat_247268513",
            [(typeof(LabelPrintHistory), nameof(LabelPrintHistory.LabelTemplateSourceFile_Id_Id))] = "Id.LabelTemplateSourceFile",
            [(typeof(LabelPrintHistory), nameof(LabelPrintHistory.LabelTemplateTagBeginDelimiter))] = "LabelTemplateTagBe_1007491035",

            // MAT_OP
            [(typeof(MaterialTrackingUnit), nameof(MaterialTrackingUnit.MaterialTrackingUnitAggregate_Id))] = "MaterialTrackingUni_412187045",
            [(typeof(MaterialTrackingUnit), nameof(MaterialTrackingUnit.MaterialTrackingUnitAggregate_IsDeleted))] = "MaterialTrackingUn_1989605691",
            [(typeof(MaterialTrackingUnitAggregate), nameof(MaterialTrackingUnitAggregate.MaterialTrackingUnitAggregatePosition_Id))] = "MaterialTrackingUni_645620061",
            [(typeof(MaterialTrackingUnitAggregate), nameof(MaterialTrackingUnitAggregate.MaterialTrackingUnitAggregatePosition_IsDeleted))] = "MaterialTrackingUni_816705575",
            [(typeof(MaterialTrackingUnitAggregateProperty), nameof(MaterialTrackingUnitAggregateProperty.MaterialTrackingUnitAggregate_Id))] = "MaterialTrackingUni_412187045",
            [(typeof(MaterialTrackingUnitAggregateProperty), nameof(MaterialTrackingUnitAggregateProperty.MaterialTrackingUnitAggregate_IsDeleted))] = "MaterialTrackingUn_1989605691",
            [(typeof(MaterialTrackingUnitAggregateTemplateProperty), nameof(MaterialTrackingUnitAggregateTemplateProperty.MaterialTrackingUnitAggregateTemplate_Id))] = "MaterialTrackingUni_694024800",
            [(typeof(MaterialTrackingUnitAggregateTemplateProperty), nameof(MaterialTrackingUnitAggregateTemplateProperty.MaterialTrackingUnitAggregateTemplate_IsDeleted))] = "MaterialTrackingUni_648533271",
            [(typeof(MaterialTrackingUnitProperty), nameof(MaterialTrackingUnitProperty.MaterialTrackingUnit_IsDeleted))] = "MaterialTrackingUnit_71333358",
            [(typeof(MaterialTrackingUnitTemplateProperty), nameof(MaterialTrackingUnitTemplateProperty.MaterialTrackingUnitTemplate_Id))] = "MaterialTrackingUn_1451530634",
            [(typeof(MaterialTrackingUnitTemplateProperty), nameof(MaterialTrackingUnitTemplateProperty.MaterialTrackingUnitTemplate_IsDeleted))] = "MaterialTrackingUni_803058733",

            // OPCUAConnect_MS
            [(typeof(EquipmentConfigurationToAutomationNodeInstance), nameof(EquipmentConfigurationToAutomationNodeInstance.EquipmentConfiguration_IsDeleted))] = "EquipmentConfigura_1094855428",

            // PICore_MS
            [(typeof(StorageHierarchy), nameof(StorageHierarchy.EquipmentGraphConfigurationNId))] = "EquipmentGraphConfi_437453656",

            // PIInterop_OP
            [(typeof(InteroperabilityData), nameof(InteroperabilityData.DestinationActualMaterialSequence))] = "DestinationActualM_1743859682",
            [(typeof(InteroperabilityData), nameof(InteroperabilityData.DestinationWorkOrderOperationNId))] = "DestinationWorkOrde_319030754",
            [(typeof(InteroperabilityDataProperty), nameof(InteroperabilityDataProperty.InteroperabilityData_IsDeleted))] = "InteroperabilityDat_755743711",

            // PITnT_OP
            [(typeof(MTUOperationTracking), nameof(MTUOperationTracking.DestinationActualMaterialSequence))] = "DestinationActualM_1743859682",
            [(typeof(MTUOperationTracking), nameof(MTUOperationTracking.DestinationWorkOrderOperationNId))] = "DestinationWorkOrde_319030754",
            [(typeof(MTUOperationTrackingProperty), nameof(MTUOperationTrackingProperty.MTUOperationTracking_IsDeleted))] = "MTUOperationTracki_1263151008",
            [(typeof(MTUTrackingInconsistency), nameof(MTUTrackingInconsistency.MTUOperationTracking_IsDeleted))] = "MTUOperationTracki_1263151008",

            // PRM_MS
            [(typeof(Person), nameof(Person.Image_Id_Id))] = "Id.Image",

            // TSK_MS
            [(typeof(TaskDefinitionContextLink), nameof(TaskDefinitionContextLink.TaskContextDefinition_IsDeleted))] =
                "TaskContextDefinit_1921968790",
            [(typeof(TaskContextDefinitionUserField), nameof(TaskContextDefinitionUserField.TaskContextDefinition_IsDeleted))] = "TaskContextDefinit_1921968790",

            // UDM_OP
            [(typeof(OperationalDataTemplateUserField), nameof(OperationalDataTemplateUserField.OperationalDataTemplate_IsDeleted))] = "OperationalDataTemp_180163150",

            // UDM_RF
            [(typeof(StatusBehaviorStatusLink), nameof(StatusBehaviorStatusLink.StatusBehaviorDefinition_IsDeleted))] =
                "StatusBehaviorDefin_368585573",
            [(typeof(NumberingPatternEntityInfo), nameof(NumberingPatternEntityInfo.NumberingPatternEntityNId_IsDeleted))] = "NumberingPatternEnt_603366691",
            [(typeof(NumberingPatternParameter), nameof(NumberingPatternParameter.NumberingPatternEntity_IsDeleted))] = "NumberingPatternEn_1617846645",

            // WI_MS
            [(typeof(WorkInstructionDefinitionParameter), nameof(WorkInstructionDefinitionParameter.WorkInstructionDefinition_IsDeleted))] = "WorkInstructionDef_1986211433",
            [(typeof(WorkInstructionTemplateParameter), nameof(WorkInstructionTemplateParameter.WorkInstructionTemplate_IsDeleted))] = "WorkInstructionTem_1634819415",

            // WI_OP
            [(typeof(WorkInstruction), nameof(WorkInstruction.WorkInstructionDefinitionRevision))] = "WorkInstructionDef_1609828362",
            [(typeof(WorkInstructionStep), nameof(WorkInstructionStep.WorkInstructionSection_IsDeleted))] = "WorkInstructionSec_1088201719",
            [(typeof(WorkInstructionStepItemLimit), nameof(WorkInstructionStepItemLimit.WorkInstructionStepItem_IsDeleted))] = "WorkInstructionSte_1940862600",
        };

    internal static string? Find(Type entityType, string propertyPath)
    {
        return PhysicalNames.GetValueOrDefault((entityType, propertyPath));
    }
}
