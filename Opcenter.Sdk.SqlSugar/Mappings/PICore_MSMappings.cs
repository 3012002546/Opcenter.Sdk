using Opcenter.Sdk.Librarys.PICore_MS.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class PICore_MSMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(OperationEquipmentSpecification)] = "dbo.OperationEquipmentS_348945849",
        [typeof(OperationMaterialSpecification)] = "dbo.OperationMaterialS_1527521490",
        [typeof(OperationMaterialSpecificationDirection)] = "dbo.OperationMaterialS_1724520051",
        [typeof(OperationMaterialSpecificationUsage)] = "dbo.OperationMaterialS_1840065191",
        [typeof(OperationParameterSpecification)] = "dbo.OperationParameterS_930477667",
        [typeof(OperationToProcessDefinition)] = "dbo.OperationToProcess_1829946536",
        [typeof(ParametersCatalogue)] = "dbo.ParametersCatalogue_679212484",
        [typeof(ProcessDefinitionEntityAssociation)] = "dbo.ProcessDefinitionE_1531735974",
        [typeof(StorageHierarchy)] = "dbo.StorageHierarchy_Si_965302140",
        [typeof(WorkMaster)] = "dbo.WorkMaster_Siemens_1174780169",
        [typeof(WorkMasterHeaderParameter)] = "dbo.WorkMasterHeaderPa_1578763129",
        [typeof(WorkMasterOperation)] = "dbo.WorkMasterOperatio_1511147805",
        [typeof(WorkMasterOperationToProcessDefinition)] = "dbo.WorkMasterOperation_346406093",
        [typeof(WorkMasterToInspectionMasterPlan)] = "dbo.WorkMasterToInspec_1101656130"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(OperationEquipmentSpecification), nameof(OperationEquipmentSpecification.IsMain))] = true,
            [(typeof(OperationEquipmentSpecification), nameof(OperationEquipmentSpecification.NId))] = true,
            [(typeof(OperationMaterialSpecification), nameof(OperationMaterialSpecification.NId))] = true,
            [(typeof(OperationMaterialSpecificationDirection), nameof(OperationMaterialSpecificationDirection.NId))] = true,
            [(typeof(OperationMaterialSpecificationUsage), nameof(OperationMaterialSpecificationUsage.NId))] = true,
            [(typeof(OperationParameterSpecification), nameof(OperationParameterSpecification.NId))] = true,
            [(typeof(OperationToProcessDefinition), nameof(OperationToProcessDefinition.NId))] = true,
            [(typeof(ParametersCatalogue), nameof(ParametersCatalogue.ParameterNId))] = true,
            [(typeof(StorageHierarchy), nameof(StorageHierarchy.NId))] = true,
            [(typeof(WorkMaster), nameof(WorkMaster.IsCurrent))] = true,
            [(typeof(WorkMaster), nameof(WorkMaster.NId))] = true,
            [(typeof(WorkMasterHeaderParameter), nameof(WorkMasterHeaderParameter.ParameterNId))] = true,
            [(typeof(WorkMasterOperation), nameof(WorkMasterOperation.IsInExecutionPropagation))] = true,
            [(typeof(WorkMasterOperation), nameof(WorkMasterOperation.NId))] = true,
            [(typeof(WorkMasterOperation), nameof(WorkMasterOperation.Sequence))] = true,
            [(typeof(WorkMasterOperationToProcessDefinition), nameof(WorkMasterOperationToProcessDefinition.IsForManualExecution))] = true,
            [(typeof(WorkMasterOperationToProcessDefinition), nameof(WorkMasterOperationToProcessDefinition.NId))] = true
        };

    protected override IReadOnlySet<(Type Entity, string Property)> OwnedProperties { get; } =
        new HashSet<(Type, string)>
        {
            (typeof(OperationMaterialSpecification), nameof(OperationMaterialSpecification.Quantity)),
            (typeof(WorkMaster), nameof(WorkMaster.Quantity))
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(WorkMaster), nameof(WorkMaster.HeaderParameters))] = ToChildren(
                nameof(WorkMasterHeaderParameter.WorkMaster_Id),
                nameof(WorkMasterHeaderParameter.WorkMaster_IsDeleted)),
            [(typeof(OperationEquipmentSpecification), nameof(OperationEquipmentSpecification.WorkMasterOperation))] = ToParent(
                nameof(OperationEquipmentSpecification.WorkMasterOperation_Id), nameof(OperationEquipmentSpecification.WorkMasterOperation_IsDeleted)),
            [(typeof(OperationMaterialSpecification), nameof(OperationMaterialSpecification.Direction))] = ToParent(
                nameof(OperationMaterialSpecification.Direction_Id), nameof(OperationMaterialSpecification.Direction_IsDeleted)),
            [(typeof(OperationMaterialSpecification), nameof(OperationMaterialSpecification.Usage))] = ToParent(
                nameof(OperationMaterialSpecification.Usage_Id), nameof(OperationMaterialSpecification.Usage_IsDeleted)),
            [(typeof(OperationMaterialSpecification), nameof(OperationMaterialSpecification.WorkMasterOperation))] = ToParent(
                nameof(OperationMaterialSpecification.WorkMasterOperation_Id), nameof(OperationMaterialSpecification.WorkMasterOperation_IsDeleted)),
            [(typeof(OperationParameterSpecification), nameof(OperationParameterSpecification.CatalogueParameter))] = ToParent(
                nameof(OperationParameterSpecification.CatalogueParameter_Id), nameof(OperationParameterSpecification.CatalogueParameter_IsDeleted)),
            [(typeof(OperationParameterSpecification), nameof(OperationParameterSpecification.WorkMasterOperation))] = ToParent(
                nameof(OperationParameterSpecification.WorkMasterOperation_Id), nameof(OperationParameterSpecification.WorkMasterOperation_IsDeleted)),
            [(typeof(OperationToProcessDefinition), nameof(OperationToProcessDefinition.Operation))] = ToParent(
                nameof(OperationToProcessDefinition.Operation_Id), nameof(OperationToProcessDefinition.Operation_IsDeleted)),
            [(typeof(WorkMaster), nameof(WorkMaster.WorkMasterOperations))] = ToChildren(
                nameof(WorkMasterOperation.WorkMaster_Id), nameof(WorkMasterOperation.WorkMaster_IsDeleted)),
            [(typeof(WorkMasterHeaderParameter), nameof(WorkMasterHeaderParameter.CatalogueParameter))] = ToParent(
                nameof(WorkMasterHeaderParameter.CatalogueParameter_Id), nameof(WorkMasterHeaderParameter.CatalogueParameter_IsDeleted)),
            [(typeof(WorkMasterHeaderParameter), nameof(WorkMasterHeaderParameter.WorkMaster))] = ToParent(
                nameof(WorkMasterHeaderParameter.WorkMaster_Id), nameof(WorkMasterHeaderParameter.WorkMaster_IsDeleted)),
            [(typeof(WorkMasterOperation), nameof(WorkMasterOperation.WorkMaster))] = ToParent(
                nameof(WorkMasterOperation.WorkMaster_Id), nameof(WorkMasterOperation.WorkMaster_IsDeleted)),
            [(typeof(WorkMasterOperation), nameof(WorkMasterOperation.OperationEquipmentSpecifications))] = ToChildren(
                nameof(OperationEquipmentSpecification.WorkMasterOperation_Id), nameof(OperationEquipmentSpecification.WorkMasterOperation_IsDeleted)),
            [(typeof(WorkMasterOperation), nameof(WorkMasterOperation.OperationMaterialSpecifications))] = ToChildren(
                nameof(OperationMaterialSpecification.WorkMasterOperation_Id), nameof(OperationMaterialSpecification.WorkMasterOperation_IsDeleted)),
            [(typeof(WorkMasterOperation), nameof(WorkMasterOperation.OperationParameterSpecifications))] = ToChildren(
                nameof(OperationParameterSpecification.WorkMasterOperation_Id), nameof(OperationParameterSpecification.WorkMasterOperation_IsDeleted)),
            [(typeof(WorkMasterOperationToProcessDefinition), nameof(WorkMasterOperationToProcessDefinition.WorkMasterOperation))] = ToParent(
                nameof(WorkMasterOperationToProcessDefinition.WorkMasterOperation_Id), nameof(WorkMasterOperationToProcessDefinition.WorkMasterOperation_IsDeleted)),
            [(typeof(WorkMasterToInspectionMasterPlan), nameof(WorkMasterToInspectionMasterPlan.WorkMaster))] = ToParent(
                nameof(WorkMasterToInspectionMasterPlan.WorkMaster_Id), nameof(WorkMasterToInspectionMasterPlan.WorkMaster_IsDeleted))
        };
}
