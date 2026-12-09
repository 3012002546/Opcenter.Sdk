using BPF_MS = Opcenter.Sdk.Librarys.BPF_MS.Entities;
using BPF_OP = Opcenter.Sdk.Librarys.BPF_OP.Entities;
using CHR_MS = Opcenter.Sdk.Librarys.CHR_MS.Entities;
using CHR_OP = Opcenter.Sdk.Librarys.CHR_OP.Entities;
using EQU_MS = Opcenter.Sdk.Librarys.EQU_MS.Entities;
using EQU_OP = Opcenter.Sdk.Librarys.EQU_OP.Entities;
using MAT_Material = Opcenter.Sdk.Librarys.MAT_MS.Entities.Material;
using MAT_MaterialGroup = Opcenter.Sdk.Librarys.MAT_MS.Entities.MaterialGroup;
using MAT_MaterialLot = Opcenter.Sdk.Librarys.MAT_OP.Entities.MaterialLot;
using MAT_MaterialTemplate = Opcenter.Sdk.Librarys.MAT_MS.Entities.MaterialTemplate;
using MAT_MaterialTrackingUnit = Opcenter.Sdk.Librarys.MAT_OP.Entities.MaterialTrackingUnit;
using MAT_MaterialTrackingUnitAggregate = Opcenter.Sdk.Librarys.MAT_OP.Entities.MaterialTrackingUnitAggregate;
using PICore_MS = Opcenter.Sdk.Librarys.PICore_MS.Entities;
using PICore_OP = Opcenter.Sdk.Librarys.PICore_OP.Entities;
using PIOrder_OP = Opcenter.Sdk.Librarys.PIOrder_OP.Entities;
using PITnT_OP = Opcenter.Sdk.Librarys.PITnT_OP.Entities;
using ProductionContext_RF = Opcenter.Sdk.Librarys.ProductionContext_RF.Entities;
using TSK_MS = Opcenter.Sdk.Librarys.TSK_MS.Entities;
using TSK_OP = Opcenter.Sdk.Librarys.TSK_OP.Entities;
using UDM_MS = Opcenter.Sdk.Librarys.UDM_MS.Entities;
using UDM_OP = Opcenter.Sdk.Librarys.UDM_OP.Entities;

namespace Opcenter.Sdk.Apps;

/// <summary>
/// Entity sets published by the PICore App.
/// </summary>
public static class PICoreApp
{
    /// <summary>
    /// Queries the ActualMaterialMTU entity set.
    /// </summary>
    public static ODataEntitySet<PICore_OP.ActualMaterialMTU> ActualMaterialMTUs { get; } = new(OpcenterApps.PICore, nameof(PICore_OP.ActualMaterialMTU));

    /// <summary>
    /// Queries the BillOfMaterials entity set.
    /// </summary>
    public static ODataEntitySet<UDM_MS.BillOfMaterials> BillOfMaterials { get; } = new(OpcenterApps.PICore, nameof(UDM_MS.BillOfMaterials));

    /// <summary>
    /// Queries the BillOfMaterialsItem entity set.
    /// </summary>
    public static ODataEntitySet<UDM_MS.BillOfMaterialsItem> BillOfMaterialsItems { get; } = new(OpcenterApps.PICore, nameof(UDM_MS.BillOfMaterialsItem));

    /// <summary>
    /// Queries the BillOfMaterialsTemplate entity set.
    /// </summary>
    public static ODataEntitySet<UDM_MS.BillOfMaterialsTemplate> BillOfMaterialsTemplates { get; } = new(OpcenterApps.PICore, nameof(UDM_MS.BillOfMaterialsTemplate));

    /// <summary>
    /// Queries the BillOfQuality entity set.
    /// </summary>
    public static ODataEntitySet<CHR_MS.BillOfQuality> BillOfQualities { get; } = new(OpcenterApps.PICore, nameof(CHR_MS.BillOfQuality));

    /// <summary>
    /// Queries the CharacteristicRepresentationFrequency entity set.
    /// </summary>
    public static ODataEntitySet<CHR_MS.CharacteristicRepresentationFrequency> CharacteristicRepresentationFrequencies { get; } = new(OpcenterApps.PICore, nameof(CHR_MS.CharacteristicRepresentationFrequency));

    /// <summary>
    /// Queries the CharacteristicRepresentation entity set.
    /// </summary>
    public static ODataEntitySet<CHR_MS.CharacteristicRepresentation> CharacteristicRepresentations { get; } = new(OpcenterApps.PICore, nameof(CHR_MS.CharacteristicRepresentation));

    /// <summary>
    /// Queries the CharacteristicSpecification entity set.
    /// </summary>
    public static ODataEntitySet<CHR_MS.CharacteristicSpecification> CharacteristicSpecifications { get; } = new(OpcenterApps.PICore, nameof(CHR_MS.CharacteristicSpecification));

    /// <summary>
    /// Queries the EquipmentConfiguration entity set.
    /// </summary>
    public static ODataEntitySet<EQU_MS.EquipmentConfiguration> EquipmentConfigurations { get; } = new(OpcenterApps.PICore, nameof(EQU_MS.EquipmentConfiguration));

    /// <summary>
    /// Queries the EquipmentGraphConfiguration entity set.
    /// </summary>
    public static ODataEntitySet<EQU_MS.EquipmentGraphConfiguration> EquipmentGraphConfigurations { get; } = new(OpcenterApps.PICore, nameof(EQU_MS.EquipmentGraphConfiguration));

    /// <summary>
    /// Queries the EquipmentGraphLink entity set.
    /// </summary>
    public static ODataEntitySet<EQU_OP.EquipmentGraphLink> EquipmentGraphLinks { get; } = new(OpcenterApps.PICore, nameof(EQU_OP.EquipmentGraphLink));

    /// <summary>
    /// Queries the EquipmentGraphNode entity set.
    /// </summary>
    public static ODataEntitySet<EQU_OP.EquipmentGraphNode> EquipmentGraphNodes { get; } = new(OpcenterApps.PICore, nameof(EQU_OP.EquipmentGraphNode));

    /// <summary>
    /// Queries the EquipmentGraphType entity set.
    /// </summary>
    public static ODataEntitySet<EQU_MS.EquipmentGraphType> EquipmentGraphTypes { get; } = new(OpcenterApps.PICore, nameof(EQU_MS.EquipmentGraphType));

    /// <summary>
    /// Queries the EquipmentGroupConfiguration entity set.
    /// </summary>
    public static ODataEntitySet<EQU_MS.EquipmentGroupConfiguration> EquipmentGroupConfigurations { get; } = new(OpcenterApps.PICore, nameof(EQU_MS.EquipmentGroupConfiguration));

    /// <summary>
    /// Queries the EquipmentGroup entity set.
    /// </summary>
    public static ODataEntitySet<EQU_OP.EquipmentGroup> EquipmentGroups { get; } = new(OpcenterApps.PICore, nameof(EQU_OP.EquipmentGroup));

    /// <summary>
    /// Queries the EquipmentOperationTrackingProperty entity set.
    /// </summary>
    public static ODataEntitySet<PITnT_OP.EquipmentOperationTrackingProperty> EquipmentOperationTrackingProperties { get; } = new(OpcenterApps.PICore, nameof(PITnT_OP.EquipmentOperationTrackingProperty));

    /// <summary>
    /// Queries the EquipmentOperationTrackingPropertyAttribute entity set.
    /// </summary>
    public static ODataEntitySet<PITnT_OP.EquipmentOperationTrackingPropertyAttribute> EquipmentOperationTrackingPropertyAttributes { get; } = new(OpcenterApps.PICore, nameof(PITnT_OP.EquipmentOperationTrackingPropertyAttribute));

    /// <summary>
    /// Queries the EquipmentOperationTracking entity set.
    /// </summary>
    public static ODataEntitySet<PITnT_OP.EquipmentOperationTracking> EquipmentOperationTrackings { get; } = new(OpcenterApps.PICore, nameof(PITnT_OP.EquipmentOperationTracking));

    /// <summary>
    /// Queries the EquipmentProperty entity set.
    /// </summary>
    public static ODataEntitySet<EQU_OP.EquipmentProperty> EquipmentProperties { get; } = new(OpcenterApps.PICore, nameof(EQU_OP.EquipmentProperty));

    /// <summary>
    /// Queries the EquipmentPropertyAttribute entity set.
    /// </summary>
    public static ODataEntitySet<EQU_OP.EquipmentPropertyAttribute> EquipmentPropertyAttributes { get; } = new(OpcenterApps.PICore, nameof(EQU_OP.EquipmentPropertyAttribute));

    /// <summary>
    /// Queries the Equipment entity set.
    /// </summary>
    public static ODataEntitySet<EQU_OP.Equipment> Equipments { get; } = new(OpcenterApps.PICore, nameof(EQU_OP.Equipment));

    /// <summary>
    /// Queries the InspectionOperation entity set.
    /// </summary>
    public static ODataEntitySet<CHR_MS.InspectionOperation> InspectionOperations { get; } = new(OpcenterApps.PICore, nameof(CHR_MS.InspectionOperation));

    /// <summary>
    /// Queries the InspectionOrderOperation entity set.
    /// </summary>
    public static ODataEntitySet<CHR_OP.InspectionOrderOperation> InspectionOrderOperations { get; } = new(OpcenterApps.PICore, nameof(CHR_OP.InspectionOrderOperation));

    /// <summary>
    /// Queries the InspectionOrderOperationWorkProcess entity set.
    /// </summary>
    public static ODataEntitySet<CHR_OP.InspectionOrderOperationWorkProcess> InspectionOrderOperationWorkProcesses { get; } = new(OpcenterApps.PICore, nameof(CHR_OP.InspectionOrderOperationWorkProcess));

    /// <summary>
    /// Queries the InspectionOrder entity set.
    /// </summary>
    public static ODataEntitySet<CHR_OP.InspectionOrder> InspectionOrders { get; } = new(OpcenterApps.PICore, nameof(CHR_OP.InspectionOrder));

    /// <summary>
    /// Queries the InspectionOrderToWorkOrder entity set.
    /// </summary>
    public static ODataEntitySet<PICore_OP.InspectionOrderToWorkOrder> InspectionOrderToWorkOrders { get; } = new(OpcenterApps.PICore, nameof(PICore_OP.InspectionOrderToWorkOrder));

    /// <summary>
    /// Queries the MasterDataTemplate entity set.
    /// </summary>
    public static ODataEntitySet<UDM_MS.MasterDataTemplate> MasterDataTemplates { get; } = new(OpcenterApps.PICore, nameof(UDM_MS.MasterDataTemplate));

    /// <summary>
    /// Queries the MAT_MaterialGroup entity set.
    /// </summary>
    public static ODataEntitySet<MAT_MaterialGroup> MaterialGroups { get; } = new(OpcenterApps.PICore, nameof(MAT_MaterialGroup));

    /// <summary>
    /// Queries the MAT_MaterialLot entity set.
    /// </summary>
    public static ODataEntitySet<MAT_MaterialLot> MaterialLots { get; } = new(OpcenterApps.PICore, nameof(MAT_MaterialLot));

    /// <summary>
    /// Queries the MaterialRequirementMTU entity set.
    /// </summary>
    public static ODataEntitySet<PICore_OP.MaterialRequirementMTU> MaterialRequirementMTUs { get; } = new(OpcenterApps.PICore, nameof(PICore_OP.MaterialRequirementMTU));

    /// <summary>
    /// Queries the MAT_Material entity set.
    /// </summary>
    public static ODataEntitySet<MAT_Material> Materials { get; } = new(OpcenterApps.PICore, nameof(MAT_Material));

    /// <summary>
    /// Queries the MAT_MaterialTemplate entity set.
    /// </summary>
    public static ODataEntitySet<MAT_MaterialTemplate> MaterialTemplates { get; } = new(OpcenterApps.PICore, nameof(MAT_MaterialTemplate));

    /// <summary>
    /// Queries the MAT_MaterialTrackingUnitAggregate entity set.
    /// </summary>
    public static ODataEntitySet<MAT_MaterialTrackingUnitAggregate> MaterialTrackingUnitAggregates { get; } = new(OpcenterApps.PICore, nameof(MAT_MaterialTrackingUnitAggregate));

    /// <summary>
    /// Queries the MAT_MaterialTrackingUnit entity set.
    /// </summary>
    public static ODataEntitySet<MAT_MaterialTrackingUnit> MaterialTrackingUnits { get; } = new(OpcenterApps.PICore, nameof(MAT_MaterialTrackingUnit));

    /// <summary>
    /// Queries the MTUOperationMaterial entity set.
    /// </summary>
    public static ODataEntitySet<PITnT_OP.MTUOperationMaterial> MTUOperationMaterials { get; } = new(OpcenterApps.PICore, nameof(PITnT_OP.MTUOperationMaterial));

    /// <summary>
    /// Queries the MTUOperationTrackingProperty entity set.
    /// </summary>
    public static ODataEntitySet<PITnT_OP.MTUOperationTrackingProperty> MTUOperationTrackingProperties { get; } = new(OpcenterApps.PICore, nameof(PITnT_OP.MTUOperationTrackingProperty));

    /// <summary>
    /// Queries the MTUOperationTracking entity set.
    /// </summary>
    public static ODataEntitySet<PITnT_OP.MTUOperationTracking> MTUOperationTrackings { get; } = new(OpcenterApps.PICore, nameof(PITnT_OP.MTUOperationTracking));

    /// <summary>
    /// Queries the MTUOperationType entity set.
    /// </summary>
    public static ODataEntitySet<PITnT_OP.MTUOperationType> MTUOperationTypes { get; } = new(OpcenterApps.PICore, nameof(PITnT_OP.MTUOperationType));

    /// <summary>
    /// Queries the MTUTrackingInconsistency entity set.
    /// </summary>
    public static ODataEntitySet<PITnT_OP.MTUTrackingInconsistency> MTUTrackingInconsistencies { get; } = new(OpcenterApps.PICore, nameof(PITnT_OP.MTUTrackingInconsistency));

    /// <summary>
    /// Queries the OperationalDataTemplate entity set.
    /// </summary>
    public static ODataEntitySet<UDM_OP.OperationalDataTemplate> OperationalDataTemplates { get; } = new(OpcenterApps.PICore, nameof(UDM_OP.OperationalDataTemplate));

    /// <summary>
    /// Queries the OperationEquipmentSpecification entity set.
    /// </summary>
    public static ODataEntitySet<PICore_MS.OperationEquipmentSpecification> OperationEquipmentSpecifications { get; } = new(OpcenterApps.PICore, nameof(PICore_MS.OperationEquipmentSpecification));

    /// <summary>
    /// Queries the OperationMaterialSpecificationDirection entity set.
    /// </summary>
    public static ODataEntitySet<PICore_MS.OperationMaterialSpecificationDirection> OperationMaterialSpecificationDirections { get; } = new(OpcenterApps.PICore, nameof(PICore_MS.OperationMaterialSpecificationDirection));

    /// <summary>
    /// Queries the OperationMaterialSpecificationInspectionDefinition entity set.
    /// </summary>
    public static ODataEntitySet<PICore_MS.OperationMaterialSpecificationInspectionDefinition> OperationMaterialSpecificationInspectionDefinitions { get; } = new(OpcenterApps.PICore, nameof(PICore_MS.OperationMaterialSpecificationInspectionDefinition));

    /// <summary>
    /// Queries the OperationMaterialSpecification entity set.
    /// </summary>
    public static ODataEntitySet<PICore_MS.OperationMaterialSpecification> OperationMaterialSpecifications { get; } = new(OpcenterApps.PICore, nameof(PICore_MS.OperationMaterialSpecification));

    /// <summary>
    /// Queries the OperationMaterialSpecificationUsage entity set.
    /// </summary>
    public static ODataEntitySet<PICore_MS.OperationMaterialSpecificationUsage> OperationMaterialSpecificationUsages { get; } = new(OpcenterApps.PICore, nameof(PICore_MS.OperationMaterialSpecificationUsage));

    /// <summary>
    /// Queries the OperationParameterSpecification entity set.
    /// </summary>
    public static ODataEntitySet<PICore_MS.OperationParameterSpecification> OperationParameterSpecifications { get; } = new(OpcenterApps.PICore, nameof(PICore_MS.OperationParameterSpecification));

    /// <summary>
    /// Queries the Operation entity set.
    /// </summary>
    public static ODataEntitySet<UDM_MS.Operation> Operations { get; } = new(OpcenterApps.PICore, nameof(UDM_MS.Operation));

    /// <summary>
    /// Queries the OperationToProcessDefinition entity set.
    /// </summary>
    public static ODataEntitySet<PICore_MS.OperationToProcessDefinition> OperationToProcessDefinitions { get; } = new(OpcenterApps.PICore, nameof(PICore_MS.OperationToProcessDefinition));

    /// <summary>
    /// Queries the OperationUserField entity set.
    /// </summary>
    public static ODataEntitySet<UDM_MS.OperationUserField> OperationUserFields { get; } = new(OpcenterApps.PICore, nameof(UDM_MS.OperationUserField));

    /// <summary>
    /// Queries the OrderOperationEquipmentRequirement entity set.
    /// </summary>
    public static ODataEntitySet<PIOrder_OP.OrderOperationEquipmentRequirement> OrderOperationEquipmentRequirements { get; } = new(OpcenterApps.PICore, nameof(PIOrder_OP.OrderOperationEquipmentRequirement));

    /// <summary>
    /// Queries the OrderOperationMaterialRequirement entity set.
    /// </summary>
    public static ODataEntitySet<PIOrder_OP.OrderOperationMaterialRequirement> OrderOperationMaterialRequirements { get; } = new(OpcenterApps.PICore, nameof(PIOrder_OP.OrderOperationMaterialRequirement));

    /// <summary>
    /// Queries the OrderOperation entity set.
    /// </summary>
    public static ODataEntitySet<PIOrder_OP.OrderOperation> OrderOperations { get; } = new(OpcenterApps.PICore, nameof(PIOrder_OP.OrderOperation));

    /// <summary>
    /// Queries the Order entity set.
    /// </summary>
    public static ODataEntitySet<PIOrder_OP.Order> Orders { get; } = new(OpcenterApps.PICore, nameof(PIOrder_OP.Order));

    /// <summary>
    /// Queries the OrderUserField entity set.
    /// </summary>
    public static ODataEntitySet<PIOrder_OP.OrderUserField> OrderUserFields { get; } = new(OpcenterApps.PICore, nameof(PIOrder_OP.OrderUserField));

    /// <summary>
    /// Queries the ParametersCatalogue entity set.
    /// </summary>
    public static ODataEntitySet<PICore_MS.ParametersCatalogue> ParametersCatalogues { get; } = new(OpcenterApps.PICore, nameof(PICore_MS.ParametersCatalogue));

    /// <summary>
    /// Queries the PartBasedChrReprContainer entity set.
    /// </summary>
    public static ODataEntitySet<CHR_OP.PartBasedChrReprContainer> PartBasedChrReprContainers { get; } = new(OpcenterApps.PICore, nameof(CHR_OP.PartBasedChrReprContainer));

    /// <summary>
    /// Queries the PartBasedInspectionExecutionCriteria entity set.
    /// </summary>
    public static ODataEntitySet<CHR_OP.PartBasedInspectionExecutionCriteria> PartBasedInspectionExecutionCriterias { get; } = new(OpcenterApps.PICore, nameof(CHR_OP.PartBasedInspectionExecutionCriteria));

    /// <summary>
    /// Queries the ProcessContextDefinition entity set.
    /// </summary>
    public static ODataEntitySet<BPF_MS.ProcessContextDefinition> ProcessContextDefinitions { get; } = new(OpcenterApps.PICore, nameof(BPF_MS.ProcessContextDefinition));

    /// <summary>
    /// Queries the ProcessDefinitionEntityAssociation entity set.
    /// </summary>
    public static ODataEntitySet<PICore_MS.ProcessDefinitionEntityAssociation> ProcessDefinitionEntityAssociations { get; } = new(OpcenterApps.PICore, nameof(PICore_MS.ProcessDefinitionEntityAssociation));

    /// <summary>
    /// Queries the ProcessDefinitionParameter entity set.
    /// </summary>
    public static ODataEntitySet<BPF_MS.ProcessDefinitionParameter> ProcessDefinitionParameters { get; } = new(OpcenterApps.PICore, nameof(BPF_MS.ProcessDefinitionParameter));

    /// <summary>
    /// Queries the ProcessDefinition entity set.
    /// </summary>
    public static ODataEntitySet<BPF_MS.ProcessDefinition> ProcessDefinitions { get; } = new(OpcenterApps.PICore, nameof(BPF_MS.ProcessDefinition));

    /// <summary>
    /// Queries the ProductionContextField entity set.
    /// </summary>
    public static ODataEntitySet<ProductionContext_RF.ProductionContextField> ProductionContextFields { get; } = new(OpcenterApps.PICore, nameof(ProductionContext_RF.ProductionContextField));

    /// <summary>
    /// Queries the ProductionContext entity set.
    /// </summary>
    public static ODataEntitySet<ProductionContext_RF.ProductionContext> ProductionContexts { get; } = new(OpcenterApps.PICore, nameof(ProductionContext_RF.ProductionContext));

    /// <summary>
    /// Queries the StorageHierarchy entity set.
    /// </summary>
    public static ODataEntitySet<PICore_MS.StorageHierarchy> StorageHierarchies { get; } = new(OpcenterApps.PICore, nameof(PICore_MS.StorageHierarchy));

    /// <summary>
    /// Queries the TaskContextDefinition entity set.
    /// </summary>
    public static ODataEntitySet<TSK_MS.TaskContextDefinition> TaskContextDefinitions { get; } = new(OpcenterApps.PICore, nameof(TSK_MS.TaskContextDefinition));

    /// <summary>
    /// Queries the TaskDefinitionParameter entity set.
    /// </summary>
    public static ODataEntitySet<TSK_MS.TaskDefinitionParameter> TaskDefinitionParameters { get; } = new(OpcenterApps.PICore, nameof(TSK_MS.TaskDefinitionParameter));

    /// <summary>
    /// Queries the TaskDefinition entity set.
    /// </summary>
    public static ODataEntitySet<TSK_MS.TaskDefinition> TaskDefinitions { get; } = new(OpcenterApps.PICore, nameof(TSK_MS.TaskDefinition));

    /// <summary>
    /// Queries the TaskParameter entity set.
    /// </summary>
    public static ODataEntitySet<TSK_OP.TaskParameter> TaskParameters { get; } = new(OpcenterApps.PICore, nameof(TSK_OP.TaskParameter));

    /// <summary>
    /// Queries the Task entity set.
    /// </summary>
    public static ODataEntitySet<TSK_OP.Task> Tasks { get; } = new(OpcenterApps.PICore, nameof(TSK_OP.Task));

    /// <summary>
    /// Queries the TaskType entity set.
    /// </summary>
    public static ODataEntitySet<TSK_MS.TaskType> TaskTypes { get; } = new(OpcenterApps.PICore, nameof(TSK_MS.TaskType));

    /// <summary>
    /// Queries the TimeBasedInspectionExecutionEngine entity set.
    /// </summary>
    public static ODataEntitySet<CHR_OP.TimeBasedInspectionExecutionEngine> TimeBasedInspectionExecutionEngines { get; } = new(OpcenterApps.PICore, nameof(CHR_OP.TimeBasedInspectionExecutionEngine));

    /// <summary>
    /// Queries the WorkMasterHeaderParameter entity set.
    /// </summary>
    public static ODataEntitySet<PICore_MS.WorkMasterHeaderParameter> WorkMasterHeaderParameters { get; } = new(OpcenterApps.PICore, nameof(PICore_MS.WorkMasterHeaderParameter));

    /// <summary>
    /// Queries the WorkMasterOperation entity set.
    /// </summary>
    public static ODataEntitySet<PICore_MS.WorkMasterOperation> WorkMasterOperations { get; } = new(OpcenterApps.PICore, nameof(PICore_MS.WorkMasterOperation));

    /// <summary>
    /// Queries the WorkMasterOperationToProcessDefinition entity set.
    /// </summary>
    public static ODataEntitySet<PICore_MS.WorkMasterOperationToProcessDefinition> WorkMasterOperationToProcessDefinitions { get; } = new(OpcenterApps.PICore, nameof(PICore_MS.WorkMasterOperationToProcessDefinition));

    /// <summary>
    /// Queries the WorkMaster entity set.
    /// </summary>
    public static ODataEntitySet<PICore_MS.WorkMaster> WorkMasters { get; } = new(OpcenterApps.PICore, nameof(PICore_MS.WorkMaster));

    /// <summary>
    /// Queries the WorkMasterToInspectionMasterPlan entity set.
    /// </summary>
    public static ODataEntitySet<PICore_MS.WorkMasterToInspectionMasterPlan> WorkMasterToInspectionMasterPlans { get; } = new(OpcenterApps.PICore, nameof(PICore_MS.WorkMasterToInspectionMasterPlan));

    /// <summary>
    /// Queries the WorkOrderContext entity set.
    /// </summary>
    public static ODataEntitySet<UDM_OP.WorkOrderContext> WorkOrderContexts { get; } = new(OpcenterApps.PICore, nameof(UDM_OP.WorkOrderContext));

    /// <summary>
    /// Queries the WorkOrderHeaderParameter entity set.
    /// </summary>
    public static ODataEntitySet<PICore_OP.WorkOrderHeaderParameter> WorkOrderHeaderParameters { get; } = new(OpcenterApps.PICore, nameof(PICore_OP.WorkOrderHeaderParameter));

    /// <summary>
    /// Queries the WorkOrderOperationActualEquipment entity set.
    /// </summary>
    public static ODataEntitySet<PICore_OP.WorkOrderOperationActualEquipment> WorkOrderOperationActualEquipments { get; } = new(OpcenterApps.PICore, nameof(PICore_OP.WorkOrderOperationActualEquipment));

    /// <summary>
    /// Queries the WorkOrderOperationActualMaterial entity set.
    /// </summary>
    public static ODataEntitySet<PICore_OP.WorkOrderOperationActualMaterial> WorkOrderOperationActualMaterials { get; } = new(OpcenterApps.PICore, nameof(PICore_OP.WorkOrderOperationActualMaterial));

    /// <summary>
    /// Queries the WorkOrderOperationEquipmentRequirement entity set.
    /// </summary>
    public static ODataEntitySet<PICore_OP.WorkOrderOperationEquipmentRequirement> WorkOrderOperationEquipmentRequirements { get; } = new(OpcenterApps.PICore, nameof(PICore_OP.WorkOrderOperationEquipmentRequirement));

    /// <summary>
    /// Queries the WorkOrderOperationInspectionRequirement entity set.
    /// </summary>
    public static ODataEntitySet<PICore_OP.WorkOrderOperationInspectionRequirement> WorkOrderOperationInspectionRequirements { get; } = new(OpcenterApps.PICore, nameof(PICore_OP.WorkOrderOperationInspectionRequirement));

    /// <summary>
    /// Queries the WorkOrderOperationMaterialRequirement entity set.
    /// </summary>
    public static ODataEntitySet<UDM_OP.WorkOrderOperationMaterialRequirement> WorkOrderOperationMaterialRequirements { get; } = new(OpcenterApps.PICore, nameof(UDM_OP.WorkOrderOperationMaterialRequirement));

    /// <summary>
    /// Queries the WorkOrderOperationParameterSpecification entity set.
    /// </summary>
    public static ODataEntitySet<PICore_OP.WorkOrderOperationParameterSpecification> WorkOrderOperationParameterSpecifications { get; } = new(OpcenterApps.PICore, nameof(PICore_OP.WorkOrderOperationParameterSpecification));

    /// <summary>
    /// Queries the WorkOrderOperation entity set.
    /// </summary>
    public static ODataEntitySet<UDM_OP.WorkOrderOperation> WorkOrderOperations { get; } = new(OpcenterApps.PICore, nameof(UDM_OP.WorkOrderOperation));

    /// <summary>
    /// Queries the WorkOrderOperationWorkProcess entity set.
    /// </summary>
    public static ODataEntitySet<PICore_OP.WorkOrderOperationWorkProcess> WorkOrderOperationWorkProcesses { get; } = new(OpcenterApps.PICore, nameof(PICore_OP.WorkOrderOperationWorkProcess));

    /// <summary>
    /// Queries the WorkOrder entity set.
    /// </summary>
    public static ODataEntitySet<UDM_OP.WorkOrder> WorkOrders { get; } = new(OpcenterApps.PICore, nameof(UDM_OP.WorkOrder));

    /// <summary>
    /// Queries the WorkOrderTemplate entity set.
    /// </summary>
    public static ODataEntitySet<UDM_OP.WorkOrderTemplate> WorkOrderTemplates { get; } = new(OpcenterApps.PICore, nameof(UDM_OP.WorkOrderTemplate));

    /// <summary>
    /// Queries the WorkProcessContext entity set.
    /// </summary>
    public static ODataEntitySet<BPF_OP.WorkProcessContext> WorkProcessContexts { get; } = new(OpcenterApps.PICore, nameof(BPF_OP.WorkProcessContext));

    /// <summary>
    /// Queries the WorkProcessContextUserField entity set.
    /// </summary>
    public static ODataEntitySet<BPF_OP.WorkProcessContextUserField> WorkProcessContextUserFields { get; } = new(OpcenterApps.PICore, nameof(BPF_OP.WorkProcessContextUserField));

    /// <summary>
    /// Queries the WorkProcess entity set.
    /// </summary>
    public static ODataEntitySet<BPF_OP.WorkProcess> WorkProcesses { get; } = new(OpcenterApps.PICore, nameof(BPF_OP.WorkProcess));

    /// <summary>
    /// Queries the WorkProcessFlowElementToken entity set.
    /// </summary>
    public static ODataEntitySet<BPF_OP.WorkProcessFlowElementToken> WorkProcessFlowElementTokens { get; } = new(OpcenterApps.PICore, nameof(BPF_OP.WorkProcessFlowElementToken));
}
