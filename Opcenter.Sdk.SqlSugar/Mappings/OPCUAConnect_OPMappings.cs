using Opcenter.Sdk.Librarys.OPCUAConnect_OP.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class OPCUAConnect_OPMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(EquipmentToAutomationNode)] = "dbo.EquipmentToAutomat_1935242997"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(EquipmentToAutomationNode), nameof(EquipmentToAutomationNode.AutomationNodeNId))] = true
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(EquipmentToAutomationNode), nameof(EquipmentToAutomationNode.Equipment))] = ToParent(
                nameof(EquipmentToAutomationNode.Equipment_Id), nameof(EquipmentToAutomationNode.Equipment_IsDeleted))
        };
}
