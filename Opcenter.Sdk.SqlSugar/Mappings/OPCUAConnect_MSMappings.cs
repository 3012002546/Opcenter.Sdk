using Opcenter.Sdk.Librarys.OPCUAConnect_MS.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class OPCUAConnect_MSMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(EquipmentConfigurationToAutomationNodeInstance)] = "dbo.EquipmentConfigura_2122470422",
        [typeof(EquipmentTypeToAutomationNodeType)] = "dbo.EquipmentTypeToAut_1351128142"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(EquipmentConfigurationToAutomationNodeInstance), nameof(EquipmentConfigurationToAutomationNodeInstance.AutomationNodeInstanceNId))] = true,
            [(typeof(EquipmentTypeToAutomationNodeType), nameof(EquipmentTypeToAutomationNodeType.AutomationNodeTypeNId))] = true
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(EquipmentConfigurationToAutomationNodeInstance), nameof(EquipmentConfigurationToAutomationNodeInstance.EquipmentConfiguration))] = ToParent(
                nameof(EquipmentConfigurationToAutomationNodeInstance.EquipmentConfiguration_Id), nameof(EquipmentConfigurationToAutomationNodeInstance.EquipmentConfiguration_IsDeleted)),
            [(typeof(EquipmentTypeToAutomationNodeType), nameof(EquipmentTypeToAutomationNodeType.EquipmentType))] = ToParent(
                nameof(EquipmentTypeToAutomationNodeType.EquipmentType_Id), nameof(EquipmentTypeToAutomationNodeType.EquipmentType_IsDeleted))
        };
}
