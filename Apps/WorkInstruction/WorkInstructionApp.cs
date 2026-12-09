using BPF_MS = Opcenter.Sdk.Librarys.BPF_MS.Entities;
using CHR_MS = Opcenter.Sdk.Librarys.CHR_MS.Entities;
using CHR_OP = Opcenter.Sdk.Librarys.CHR_OP.Entities;
using DEF_MS = Opcenter.Sdk.Librarys.DEF_MS.Entities;
using EQU_MS = Opcenter.Sdk.Librarys.EQU_MS.Entities;
using ES_MS = Opcenter.Sdk.Librarys.ES_MS.Entities;
using MAT_MS = Opcenter.Sdk.Librarys.MAT_MS.Entities;
using WI_MS = Opcenter.Sdk.Librarys.WI_MS.Entities;
using WI_OP = Opcenter.Sdk.Librarys.WI_OP.Entities;

namespace Opcenter.Sdk.Apps;

/// <summary>
/// Entity sets published by the WorkInstruction App.
/// </summary>
public static class WorkInstructionApp
{
    /// <summary>
    /// Queries the AttributiveCharacteristicSpecification entity set.
    /// </summary>
    public static ODataEntitySet<CHR_MS.AttributiveCharacteristicSpecification> AttributiveCharacteristicSpecifications { get; } = new(OpcenterApps.WorkInstruction, nameof(CHR_MS.AttributiveCharacteristicSpecification));

    /// <summary>
    /// Queries the BillOfQuality entity set.
    /// </summary>
    public static ODataEntitySet<CHR_MS.BillOfQuality> BillOfQualities { get; } = new(OpcenterApps.WorkInstruction, nameof(CHR_MS.BillOfQuality));

    /// <summary>
    /// Queries the BoQInspectionOperationLink entity set.
    /// </summary>
    public static ODataEntitySet<CHR_MS.BoQInspectionOperationLink> BoQInspectionOperationLinks { get; } = new(OpcenterApps.WorkInstruction, nameof(CHR_MS.BoQInspectionOperationLink));

    /// <summary>
    /// Queries the CandidateSerial entity set.
    /// </summary>
    public static ODataEntitySet<CHR_OP.CandidateSerial> CandidateSerials { get; } = new(OpcenterApps.WorkInstruction, nameof(CHR_OP.CandidateSerial));

    /// <summary>
    /// Queries the CharacteristicFailureAssociation entity set.
    /// </summary>
    public static ODataEntitySet<CHR_MS.CharacteristicFailureAssociation> CharacteristicFailureAssociations { get; } = new(OpcenterApps.WorkInstruction, nameof(CHR_MS.CharacteristicFailureAssociation));

    /// <summary>
    /// Queries the CharacteristicRepresentation_ESScenario entity set.
    /// </summary>
    public static ODataEntitySet<CHR_MS.CharacteristicRepresentation_ESScenario> CharacteristicRepresentation_ESScenarios { get; } = new(OpcenterApps.WorkInstruction, nameof(CHR_MS.CharacteristicRepresentation_ESScenario));

    /// <summary>
    /// Queries the CharacteristicRepresentationFrequency entity set.
    /// </summary>
    public static ODataEntitySet<CHR_MS.CharacteristicRepresentationFrequency> CharacteristicRepresentationFrequencies { get; } = new(OpcenterApps.WorkInstruction, nameof(CHR_MS.CharacteristicRepresentationFrequency));

    /// <summary>
    /// Queries the CharacteristicRepresentationReferencedEquipment entity set.
    /// </summary>
    public static ODataEntitySet<CHR_MS.CharacteristicRepresentationReferencedEquipment> CharacteristicRepresentationReferencedEquipments { get; } = new(OpcenterApps.WorkInstruction, nameof(CHR_MS.CharacteristicRepresentationReferencedEquipment));

    /// <summary>
    /// Queries the CharacteristicRepresentationReferencedMaterial entity set.
    /// </summary>
    public static ODataEntitySet<CHR_MS.CharacteristicRepresentationReferencedMaterial> CharacteristicRepresentationReferencedMaterials { get; } = new(OpcenterApps.WorkInstruction, nameof(CHR_MS.CharacteristicRepresentationReferencedMaterial));

    /// <summary>
    /// Queries the CharacteristicRepresentation entity set.
    /// </summary>
    public static ODataEntitySet<CHR_MS.CharacteristicRepresentation> CharacteristicRepresentations { get; } = new(OpcenterApps.WorkInstruction, nameof(CHR_MS.CharacteristicRepresentation));

    /// <summary>
    /// Queries the CharacteristicSpecification entity set.
    /// </summary>
    public static ODataEntitySet<CHR_MS.CharacteristicSpecification> CharacteristicSpecifications { get; } = new(OpcenterApps.WorkInstruction, nameof(CHR_MS.CharacteristicSpecification));

    /// <summary>
    /// Queries the Criticality entity set.
    /// </summary>
    public static ODataEntitySet<CHR_MS.Criticality> Criticalities { get; } = new(OpcenterApps.WorkInstruction, nameof(CHR_MS.Criticality));

    /// <summary>
    /// Queries the DCDQualityAction entity set.
    /// </summary>
    public static ODataEntitySet<DEF_MS.DCDQualityAction> DCDQualityActions { get; } = new(OpcenterApps.WorkInstruction, nameof(DEF_MS.DCDQualityAction));

    /// <summary>
    /// Queries the EquipmentConfigurationProperty entity set.
    /// </summary>
    public static ODataEntitySet<EQU_MS.EquipmentConfigurationProperty> EquipmentConfigurationProperties { get; } = new(OpcenterApps.WorkInstruction, nameof(EQU_MS.EquipmentConfigurationProperty));

    /// <summary>
    /// Queries the EquipmentConfiguration entity set.
    /// </summary>
    public static ODataEntitySet<EQU_MS.EquipmentConfiguration> EquipmentConfigurations { get; } = new(OpcenterApps.WorkInstruction, nameof(EQU_MS.EquipmentConfiguration));

    /// <summary>
    /// Queries the EquipmentGraphConfiguration entity set.
    /// </summary>
    public static ODataEntitySet<EQU_MS.EquipmentGraphConfiguration> EquipmentGraphConfigurations { get; } = new(OpcenterApps.WorkInstruction, nameof(EQU_MS.EquipmentGraphConfiguration));

    /// <summary>
    /// Queries the EquipmentGraphLinkConfiguration entity set.
    /// </summary>
    public static ODataEntitySet<EQU_MS.EquipmentGraphLinkConfiguration> EquipmentGraphLinkConfigurations { get; } = new(OpcenterApps.WorkInstruction, nameof(EQU_MS.EquipmentGraphLinkConfiguration));

    /// <summary>
    /// Queries the EquipmentGraphNodeConfiguration entity set.
    /// </summary>
    public static ODataEntitySet<EQU_MS.EquipmentGraphNodeConfiguration> EquipmentGraphNodeConfigurations { get; } = new(OpcenterApps.WorkInstruction, nameof(EQU_MS.EquipmentGraphNodeConfiguration));

    /// <summary>
    /// Queries the EquipmentGraphType entity set.
    /// </summary>
    public static ODataEntitySet<EQU_MS.EquipmentGraphType> EquipmentGraphTypes { get; } = new(OpcenterApps.WorkInstruction, nameof(EQU_MS.EquipmentGraphType));

    /// <summary>
    /// Queries the FailureReference entity set.
    /// </summary>
    public static ODataEntitySet<CHR_MS.FailureReference> FailureReferences { get; } = new(OpcenterApps.WorkInstruction, nameof(CHR_MS.FailureReference));

    /// <summary>
    /// Queries the Failure entity set.
    /// </summary>
    public static ODataEntitySet<DEF_MS.Failure> Failures { get; } = new(OpcenterApps.WorkInstruction, nameof(DEF_MS.Failure));

    /// <summary>
    /// Queries the InspectionAcquisitionContext entity set.
    /// </summary>
    public static ODataEntitySet<CHR_OP.InspectionAcquisitionContext> InspectionAcquisitionContexts { get; } = new(OpcenterApps.WorkInstruction, nameof(CHR_OP.InspectionAcquisitionContext));

    /// <summary>
    /// Queries the InspectionExecutionEngine entity set.
    /// </summary>
    public static ODataEntitySet<CHR_OP.InspectionExecutionEngine> InspectionExecutionEngines { get; } = new(OpcenterApps.WorkInstruction, nameof(CHR_OP.InspectionExecutionEngine));

    /// <summary>
    /// Queries the InspectionOperationProcessDefintionLink entity set.
    /// </summary>
    public static ODataEntitySet<CHR_MS.InspectionOperationProcessDefintionLink> InspectionOperationProcessDefintionLinks { get; } = new(OpcenterApps.WorkInstruction, nameof(CHR_MS.InspectionOperationProcessDefintionLink));

    /// <summary>
    /// Queries the InspectionOperation entity set.
    /// </summary>
    public static ODataEntitySet<CHR_MS.InspectionOperation> InspectionOperations { get; } = new(OpcenterApps.WorkInstruction, nameof(CHR_MS.InspectionOperation));

    /// <summary>
    /// Queries the InspectionOrderOperation entity set.
    /// </summary>
    public static ODataEntitySet<CHR_OP.InspectionOrderOperation> InspectionOrderOperations { get; } = new(OpcenterApps.WorkInstruction, nameof(CHR_OP.InspectionOrderOperation));

    /// <summary>
    /// Queries the InspectionOrderOperationWorkProcess entity set.
    /// </summary>
    public static ODataEntitySet<CHR_OP.InspectionOrderOperationWorkProcess> InspectionOrderOperationWorkProcesses { get; } = new(OpcenterApps.WorkInstruction, nameof(CHR_OP.InspectionOrderOperationWorkProcess));

    /// <summary>
    /// Queries the InspectionOrder entity set.
    /// </summary>
    public static ODataEntitySet<CHR_OP.InspectionOrder> InspectionOrders { get; } = new(OpcenterApps.WorkInstruction, nameof(CHR_OP.InspectionOrder));

    /// <summary>
    /// Queries the InspectionSample entity set.
    /// </summary>
    public static ODataEntitySet<CHR_OP.InspectionSample> InspectionSamples { get; } = new(OpcenterApps.WorkInstruction, nameof(CHR_OP.InspectionSample));

    /// <summary>
    /// Queries the InspectionValue entity set.
    /// </summary>
    public static ODataEntitySet<CHR_OP.InspectionValue> InspectionValues { get; } = new(OpcenterApps.WorkInstruction, nameof(CHR_OP.InspectionValue));

    /// <summary>
    /// Queries the MaterialGroup entity set.
    /// </summary>
    public static ODataEntitySet<MAT_MS.MaterialGroup> MaterialGroups { get; } = new(OpcenterApps.WorkInstruction, nameof(MAT_MS.MaterialGroup));

    /// <summary>
    /// Queries the Material entity set.
    /// </summary>
    public static ODataEntitySet<MAT_MS.Material> Materials { get; } = new(OpcenterApps.WorkInstruction, nameof(MAT_MS.Material));

    /// <summary>
    /// Queries the PartBasedChrReprContainer entity set.
    /// </summary>
    public static ODataEntitySet<CHR_OP.PartBasedChrReprContainer> PartBasedChrReprContainers { get; } = new(OpcenterApps.WorkInstruction, nameof(CHR_OP.PartBasedChrReprContainer));

    /// <summary>
    /// Queries the PartBasedInspectionExecutionCriteria entity set.
    /// </summary>
    public static ODataEntitySet<CHR_OP.PartBasedInspectionExecutionCriteria> PartBasedInspectionExecutionCriterias { get; } = new(OpcenterApps.WorkInstruction, nameof(CHR_OP.PartBasedInspectionExecutionCriteria));

    /// <summary>
    /// Queries the ProcessContextDefinition entity set.
    /// </summary>
    public static ODataEntitySet<BPF_MS.ProcessContextDefinition> ProcessContextDefinitions { get; } = new(OpcenterApps.WorkInstruction, nameof(BPF_MS.ProcessContextDefinition));

    /// <summary>
    /// Queries the ProcessDefinition entity set.
    /// </summary>
    public static ODataEntitySet<BPF_MS.ProcessDefinition> ProcessDefinitions { get; } = new(OpcenterApps.WorkInstruction, nameof(BPF_MS.ProcessDefinition));

    /// <summary>
    /// Queries the QualityAction entity set.
    /// </summary>
    public static ODataEntitySet<DEF_MS.QualityAction> QualityActions { get; } = new(OpcenterApps.WorkInstruction, nameof(DEF_MS.QualityAction));

    /// <summary>
    /// Queries the QualitySubAction entity set.
    /// </summary>
    public static ODataEntitySet<DEF_MS.QualitySubAction> QualitySubActions { get; } = new(OpcenterApps.WorkInstruction, nameof(DEF_MS.QualitySubAction));

    /// <summary>
    /// Queries the RuntimeCharacteristicRepresentationContainer entity set.
    /// </summary>
    public static ODataEntitySet<CHR_OP.RuntimeCharacteristicRepresentationContainer> RuntimeCharacteristicRepresentationContainers { get; } = new(OpcenterApps.WorkInstruction, nameof(CHR_OP.RuntimeCharacteristicRepresentationContainer));

    /// <summary>
    /// Queries the RuntimeCharacteristicRepresentation entity set.
    /// </summary>
    public static ODataEntitySet<CHR_OP.RuntimeCharacteristicRepresentation> RuntimeCharacteristicRepresentations { get; } = new(OpcenterApps.WorkInstruction, nameof(CHR_OP.RuntimeCharacteristicRepresentation));

    /// <summary>
    /// Queries the ScenarioConfiguration entity set.
    /// </summary>
    public static ODataEntitySet<ES_MS.ScenarioConfiguration> ScenarioConfigurations { get; } = new(OpcenterApps.WorkInstruction, nameof(ES_MS.ScenarioConfiguration));

    /// <summary>
    /// Queries the SignatureConfiguration entity set.
    /// </summary>
    public static ODataEntitySet<ES_MS.SignatureConfiguration> SignatureConfigurations { get; } = new(OpcenterApps.WorkInstruction, nameof(ES_MS.SignatureConfiguration));

    /// <summary>
    /// Queries the TimeBasedInspectionExecutionEngine entity set.
    /// </summary>
    public static ODataEntitySet<CHR_OP.TimeBasedInspectionExecutionEngine> TimeBasedInspectionExecutionEngines { get; } = new(OpcenterApps.WorkInstruction, nameof(CHR_OP.TimeBasedInspectionExecutionEngine));

    /// <summary>
    /// Queries the VariableCharacteristicSpecification entity set.
    /// </summary>
    public static ODataEntitySet<CHR_MS.VariableCharacteristicSpecification> VariableCharacteristicSpecifications { get; } = new(OpcenterApps.WorkInstruction, nameof(CHR_MS.VariableCharacteristicSpecification));

    /// <summary>
    /// Queries the VisualCharacteristicSpecification entity set.
    /// </summary>
    public static ODataEntitySet<CHR_MS.VisualCharacteristicSpecification> VisualCharacteristicSpecifications { get; } = new(OpcenterApps.WorkInstruction, nameof(CHR_MS.VisualCharacteristicSpecification));

    /// <summary>
    /// Queries the VisualDetectedFailure entity set.
    /// </summary>
    public static ODataEntitySet<CHR_OP.VisualDetectedFailure> VisualDetectedFailures { get; } = new(OpcenterApps.WorkInstruction, nameof(CHR_OP.VisualDetectedFailure));

    /// <summary>
    /// Queries the WI_ESScenario entity set.
    /// </summary>
    public static ODataEntitySet<WI_MS.WI_ESScenario> WI_ESScenarios { get; } = new(OpcenterApps.WorkInstruction, nameof(WI_MS.WI_ESScenario));

    /// <summary>
    /// Queries the WorkInstructionDefinitionParameter entity set.
    /// </summary>
    public static ODataEntitySet<WI_MS.WorkInstructionDefinitionParameter> WorkInstructionDefinitionParameters { get; } = new(OpcenterApps.WorkInstruction, nameof(WI_MS.WorkInstructionDefinitionParameter));

    /// <summary>
    /// Queries the WorkInstructionDefinition entity set.
    /// </summary>
    public static ODataEntitySet<WI_MS.WorkInstructionDefinition> WorkInstructionDefinitions { get; } = new(OpcenterApps.WorkInstruction, nameof(WI_MS.WorkInstructionDefinition));

    /// <summary>
    /// Queries the WorkInstructionParameter entity set.
    /// </summary>
    public static ODataEntitySet<WI_OP.WorkInstructionParameter> WorkInstructionParameters { get; } = new(OpcenterApps.WorkInstruction, nameof(WI_OP.WorkInstructionParameter));

    /// <summary>
    /// Queries the WorkInstruction entity set.
    /// </summary>
    public static ODataEntitySet<WI_OP.WorkInstruction> WorkInstructions { get; } = new(OpcenterApps.WorkInstruction, nameof(WI_OP.WorkInstruction));

    /// <summary>
    /// Queries the WorkInstructionSection entity set.
    /// </summary>
    public static ODataEntitySet<WI_OP.WorkInstructionSection> WorkInstructionSections { get; } = new(OpcenterApps.WorkInstruction, nameof(WI_OP.WorkInstructionSection));

    /// <summary>
    /// Queries the WorkInstructionStepItemLimit entity set.
    /// </summary>
    public static ODataEntitySet<WI_OP.WorkInstructionStepItemLimit> WorkInstructionStepItemLimits { get; } = new(OpcenterApps.WorkInstruction, nameof(WI_OP.WorkInstructionStepItemLimit));

    /// <summary>
    /// Queries the WorkInstructionStepItem entity set.
    /// </summary>
    public static ODataEntitySet<WI_OP.WorkInstructionStepItem> WorkInstructionStepItems { get; } = new(OpcenterApps.WorkInstruction, nameof(WI_OP.WorkInstructionStepItem));

    /// <summary>
    /// Queries the WorkInstructionStep entity set.
    /// </summary>
    public static ODataEntitySet<WI_OP.WorkInstructionStep> WorkInstructionSteps { get; } = new(OpcenterApps.WorkInstruction, nameof(WI_OP.WorkInstructionStep));

    /// <summary>
    /// Queries the WorkInstructionTemplateParameter entity set.
    /// </summary>
    public static ODataEntitySet<WI_MS.WorkInstructionTemplateParameter> WorkInstructionTemplateParameters { get; } = new(OpcenterApps.WorkInstruction, nameof(WI_MS.WorkInstructionTemplateParameter));

    /// <summary>
    /// Queries the WorkInstructionTemplate entity set.
    /// </summary>
    public static ODataEntitySet<WI_MS.WorkInstructionTemplate> WorkInstructionTemplates { get; } = new(OpcenterApps.WorkInstruction, nameof(WI_MS.WorkInstructionTemplate));
}
