namespace Opcenter.Sdk;

/// <summary>
/// Maps the standard CLR extensions to the full OP EntityType shared by OData and SQL Server.
/// </summary>
public static class StandardFacetTypes
{
    private static readonly IReadOnlyDictionary<Type, string> Names = new Dictionary<Type, string>
    {
        [typeof(Librarys.ApplicationLogExt.Facets.ApplicationLogExtension)] =
            "Siemens.OpcenterEX.PR.OperationalData.ApplicationLogExt.OPModel.DataModel.ApplicationLogExtension",
        [typeof(Librarys.EquipAllocation_MS.Facets.EquipmentAllocationPropertiesConfiguration)] =
            "Siemens.OpcenterEX.PR.MasterData.EquipAllocation_MS.MSModel.DataModel.EquipmentAllocationPropertiesConfiguration",
        [typeof(Librarys.EquipAllocation_MS.Facets.EquipmentAllocationTaskDefinition)] =
            "Siemens.OpcenterEX.PR.MasterData.EquipAllocation_MS.MSModel.DataModel.EquipmentAllocationTaskDefinition",
        [typeof(Librarys.EquipAllocation_OP.Facets.EquipmentAllocationProperties)] =
            "Siemens.OpcenterEX.PR.OperationalData.EquipAllocation_OP.OPModel.DataModel.EquipmentAllocationProperties",
        [typeof(Librarys.EquipAllocation_OP.Facets.EquipmentAllocationTask)] =
            "Siemens.OpcenterEX.PR.OperationalData.EquipAllocation_OP.OPModel.DataModel.EquipmentAllocationTask",
        [typeof(Librarys.EquipmentLabeling_MS.Facets.EquipConfigLabeling)] =
            "Siemens.OpcenterEX.FN.MasterData.EquipmentLabeling_MS.MSModel.DataModel.EquipConfigLabeling",
        [typeof(Librarys.EquipmentLabeling_OP.Facets.EquipLabeling)] =
            "Siemens.OpcenterEX.FN.OperationalData.EquipmentLabeling_OP.OPModel.DataModel.EquipLabeling",
        [typeof(Librarys.MaterialLabeling_MS.Facets.MaterialLabeling)] =
            "Siemens.OpcenterEX.FN.MasterData.MaterialLabeling_MS.MSModel.DataModel.MaterialLabeling",
        [typeof(Librarys.MaterialLabeling_OP.Facets.MaterialTrackingUnitAggregateLabeling)] =
            "Siemens.OpcenterEX.FN.OperationalData.MaterialLabeling_OP.OPModel.DataModel.MaterialTrackingUnitAggregateLabeling",
        [typeof(Librarys.MaterialLabeling_OP.Facets.MaterialTrackingUnitAggregateTemplateLabeling)] =
            "Siemens.OpcenterEX.FN.OperationalData.MaterialLabeling_OP.OPModel.DataModel.MaterialTrackingUnitAggregateTemplateLabeling",
        [typeof(Librarys.OPCUAHandshake_OP.Facets.OutMsgQueueExtended)] =
            "Siemens.OpcenterEX.PR.OperationalData.OPCUAHandshake_OP.OPModel.DataModel.OutMsgQueueExtended",
        [typeof(Librarys.PICore_MS.Facets.BillOfMaterialsExtended)] =
            "Siemens.SimaticIT.UAPI.MasterData.PICore_MS.MSModel.DataModel.BillOfMaterialsExtended",
        [typeof(Librarys.PICore_MS.Facets.ProcessDefinitionParametersMapping)] =
            "Siemens.SimaticIT.UAPI.MasterData.PICore_MS.MSModel.DataModel.ProcessDefinitionParametersMapping",
        [typeof(Librarys.PICore_OP.Facets.WorkOrderExtended)] =
            "Siemens.SimaticIT.UAPI.OperationalData.PICore_OP.OPModel.DataModel.WorkOrderExtended",
        [typeof(Librarys.PICore_OP.Facets.WorkOrderOperationExtended)] =
            "Siemens.SimaticIT.UAPI.OperationalData.PICore_OP.OPModel.DataModel.WorkOrderOperationExtended",
        [typeof(Librarys.PICore_OP.Facets.WorkOrderOperationMaterialRequirementExtended)] =
            "Siemens.SimaticIT.UAPI.OperationalData.PICore_OP.OPModel.DataModel.WorkOrderOperationMaterialRequirementExtended",
        [typeof(Librarys.PICore_OP.Facets.WorkProcessParametersMapping)] =
            "Siemens.SimaticIT.UAPI.OperationalData.PICore_OP.OPModel.DataModel.WorkProcessParametersMapping",
        [typeof(Librarys.PIEquipment_MS.Facets.MaterialBehaviorConfiguration)] =
            "Siemens.SimaticIT.UAPI.MasterData.PIEquipment_MS.MSModel.DataModel.MaterialBehaviorConfiguration",
        [typeof(Librarys.PIEquipment_MS.Facets.ProcessAdditionalPropertiesConfiguration)] =
            "Siemens.SimaticIT.UAPI.MasterData.PIEquipment_MS.MSModel.DataModel.ProcessAdditionalPropertiesConfiguration",
        [typeof(Librarys.PIEquipment_OP.Facets.MaterialBehavior)] =
            "Siemens.SimaticIT.UAPI.OperationalData.PIEquipment_OP.OPModel.DataModel.MaterialBehavior",
        [typeof(Librarys.PIEquipment_OP.Facets.ProcessAdditionalProperties)] =
            "Siemens.SimaticIT.UAPI.OperationalData.PIEquipment_OP.OPModel.DataModel.ProcessAdditionalProperties",
        [typeof(Librarys.PIMaterial_MS.Facets.MaterialPropertyExt)] =
            "Siemens.SimaticIT.UAPI.MasterData.PIMaterial_MS.MSModel.DataModel.MaterialPropertyExt",
        [typeof(Librarys.PIMaterial_MS.Facets.ProcessAdditionalProperties)] =
            "Siemens.SimaticIT.UAPI.MasterData.PIMaterial_MS.MSModel.DataModel.ProcessAdditionalProperties",
        [typeof(Librarys.PIMaterial_OP.Facets.MaterialLotProcessAdditionalProperties)] =
            "Siemens.SimaticIT.UAPI.OperationalData.PIMaterial_OP.OPModel.DataModel.MaterialLotProcessAdditionalProperties",
        [typeof(Librarys.Read_Chn.Facets.FormulaParameterInfo)] =
            "Siemens.SimaticIT.UAPI.MasterData.Read_Chn.MSModel.DataModel.FormulaParameterInfo",
        [typeof(Librarys.Read_Chn.Facets.MasterRecipeParameterInfo)] =
            "Siemens.SimaticIT.UAPI.MasterData.Read_Chn.MSModel.DataModel.MasterRecipeParameterInfo",
        [typeof(Librarys.Sampling_OP.Facets.InspectionSampleWithEXPRSample)] =
            "Siemens.OpcenterEX.PR.OperationalData.Sampling_OP.OPModel.DataModel.InspectionSampleWithEXPRSample",
        [typeof(Librarys.Sampling_OP.Facets.RecurringTimer)] =
            "Siemens.OpcenterEX.PR.OperationalData.Sampling_OP.OPModel.DataModel.RecurringTimer",
        [typeof(Librarys.Scale_MS.Facets.ScaleConfigurationProperties)] =
            "Siemens.OpcenterEX.PR.MasterData.Scale_MS.MSModel.DataModel.ScaleConfigurationProperties",
        [typeof(Librarys.Scale_OP.Facets.ScaleProperties)] =
            "Siemens.OpcenterEX.PR.OperationalData.Scale_OP.OPModel.DataModel.ScaleProperties",
        [typeof(Librarys.SearchTask_MS.Facets.SearchTaskDefinition)] =
            "Siemens.OpcenterEX.FN.MasterData.SearchTask_MS.MSModel.DataModel.SearchTaskDefinition",
        [typeof(Librarys.SearchTask_OP.Facets.SearchTask)] =
            "Siemens.OpcenterEX.FN.OperationalData.SearchTask_OP.OPModel.DataModel.SearchTask",
    };

    private static readonly IReadOnlyDictionary<string, Type> Types =
        Names.ToDictionary(pair => pair.Value, pair => pair.Key, StringComparer.Ordinal);

    /// <summary>
    /// Returns the full model name of a built-in extension.
    /// </summary>
    public static string GetEntityType<TFacet>() where TFacet : Facet
    {
        return Names.TryGetValue(typeof(TFacet), out var name) ? name
            : throw new ArgumentException($"{typeof(TFacet).Name} is not a standard Opcenter facet.");
    }

    internal static Type Resolve(Type facetBase, string? entityType)
    {
        return entityType is not null && Types.TryGetValue(entityType, out var type) && facetBase.IsAssignableFrom(type)
            ? type : facetBase;
    }
}
