using Opcenter.Sdk.Librarys.EQU_OP.Entities;
using global::SqlSugar;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class EQU_OPMappings : StandardEntityMappings
{
    private const string EquipmentTable = "dbo.Equipment_Siemens__2037264456";
    private const string EquipmentGroupTable = "dbo.EquipmentGroup_Sie_1867483323";

    private static readonly AssociationTable EquipmentGroups = new(
        typeof(EquipmentGroupLink),
        "dbo.EquipmentGroup-To-_1926046055",
        new(EquipmentTable,
            nameof(EquipmentGroupLink.Equipment_Id),
            nameof(EquipmentGroupLink.Equipment_IsDeleted)),
        new(EquipmentGroupTable,
            nameof(EquipmentGroupLink.EquipmentGroup_Id),
            nameof(EquipmentGroupLink.EquipmentGroup_IsDeleted)));

    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(EquipmentGroupLink)] = EquipmentGroups.Table,
        [typeof(Equipment)] = EquipmentTable,
        [typeof(EquipmentGraphLink)] = "dbo.EquipmentGraphLink_2139309559",
        [typeof(EquipmentGraphNode)] = "dbo.EquipmentGraphNode__200408322",
        [typeof(EquipmentGroup)] = EquipmentGroupTable,
        [typeof(EquipmentProperty)] = "dbo.EquipmentProperty__1827472024",
        [typeof(EquipmentPropertyAttribute)] = "dbo.EquipmentPropertyA_2086649812",
        [typeof(EquipmentStateMachine)] = "dbo.EquipmentStateMachi_443044294"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(Equipment), nameof(Equipment.NId))] = true,
            [(typeof(EquipmentGraphLink), nameof(EquipmentGraphLink.EquipmentGraphLinkConfigurationId))] = true,
            [(typeof(EquipmentGraphNode), nameof(EquipmentGraphNode.EquipmentGraphNodeConfigurationId))] = true,
            [(typeof(EquipmentGraphNode), nameof(EquipmentGraphNode.OffsetX))] = true,
            [(typeof(EquipmentGraphNode), nameof(EquipmentGraphNode.OffsetY))] = true,
            [(typeof(EquipmentGroup), nameof(EquipmentGroup.EquipmentGroupConfigurationId))] = true,
            [(typeof(EquipmentGroup), nameof(EquipmentGroup.NId))] = true,
            [(typeof(EquipmentProperty), nameof(EquipmentProperty.NId))] = true,
            [(typeof(EquipmentProperty), nameof(EquipmentProperty.PropertyType))] = true,
            [(typeof(EquipmentPropertyAttribute), nameof(EquipmentPropertyAttribute.AttributeType))] = true,
            [(typeof(EquipmentPropertyAttribute), nameof(EquipmentPropertyAttribute.NId))] = true
        };

    protected override IReadOnlySet<(Type Entity, string Property)> OwnedProperties { get; } =
        new HashSet<(Type, string)>
        {
            (typeof(Equipment), nameof(Equipment.Status)),
            (typeof(EquipmentStateMachine), nameof(EquipmentStateMachine.Status))
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(Equipment), nameof(Equipment.StateMachines))] = ToChildren(
                nameof(EquipmentStateMachine.Equipment_Id),
                nameof(EquipmentStateMachine.Equipment_IsDeleted)),
            [(typeof(Equipment), nameof(Equipment.EquipmentProperties))] = ToChildren(
                nameof(EquipmentProperty.Equipment_Id),
                nameof(EquipmentProperty.Equipment_IsDeleted)),
            [(typeof(EquipmentGraphLink), nameof(EquipmentGraphLink.Destination))] = ToParent(
                nameof(EquipmentGraphLink.Destination_Id), nameof(EquipmentGraphLink.Destination_IsDeleted)),
            [(typeof(EquipmentGraphLink), nameof(EquipmentGraphLink.Source))] = ToParent(
                nameof(EquipmentGraphLink.Source_Id), nameof(EquipmentGraphLink.Source_IsDeleted)),
            [(typeof(EquipmentProperty), nameof(EquipmentProperty.Equipment))] = ToParent(
                nameof(EquipmentProperty.Equipment_Id), nameof(EquipmentProperty.Equipment_IsDeleted)),
            [(typeof(EquipmentProperty), nameof(EquipmentProperty.EquipmentPropertyAttributes))] = ToChildren(
                nameof(EquipmentPropertyAttribute.EquipmentProperty_Id), nameof(EquipmentPropertyAttribute.EquipmentProperty_IsDeleted)),
            [(typeof(EquipmentPropertyAttribute), nameof(EquipmentPropertyAttribute.EquipmentProperty))] = ToParent(
                nameof(EquipmentPropertyAttribute.EquipmentProperty_Id), nameof(EquipmentPropertyAttribute.EquipmentProperty_IsDeleted)),
            [(typeof(EquipmentStateMachine), nameof(EquipmentStateMachine.Equipment))] = ToParent(
                nameof(EquipmentStateMachine.Equipment_Id), nameof(EquipmentStateMachine.Equipment_IsDeleted))
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), Func<Navigate>> AssociationNavigations { get; } =
        new Dictionary<(Type, string), Func<Navigate>>
        {
            [(typeof(Equipment), nameof(Equipment.EquipmentGroups))] = EquipmentGroups.FromLeft,
            [(typeof(EquipmentGroup), nameof(EquipmentGroup.Equipment))] = EquipmentGroups.FromRight
        };

    private sealed class EquipmentGroupLink
    {
        public Guid Equipment_Id { get; set; }

        public long? Equipment_IsDeleted { get; set; }

        public Guid EquipmentGroup_Id { get; set; }

        public long? EquipmentGroup_IsDeleted { get; set; }
    }
}
