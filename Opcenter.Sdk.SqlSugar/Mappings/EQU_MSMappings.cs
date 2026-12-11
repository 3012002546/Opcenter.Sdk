using Opcenter.Sdk.Librarys.EQU_MS.Entities;
using global::SqlSugar;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class EQU_MSMappings : StandardEntityMappings
{
    private const string EquipmentConfigurationTable = "dbo.EquipmentConfigura_2026297865";
    private const string EquipmentGroupConfigurationTable = "dbo.EquipmentGroupConf_1348866725";

    private static readonly AssociationTable ConfigurationGroups = new(
        typeof(EquipmentConfigurationGroupLink),
        "dbo.EquipmentGroupConf_1916788568",
        new(EquipmentConfigurationTable,
            nameof(EquipmentConfigurationGroupLink.EquipmentConfiguration_Id),
            nameof(EquipmentConfigurationGroupLink.EquipmentConfiguration_IsDeleted)),
        new(EquipmentGroupConfigurationTable,
            nameof(EquipmentConfigurationGroupLink.EquipmentGroupConfiguration_Id),
            nameof(EquipmentConfigurationGroupLink.EquipmentGroupConfiguration_IsDeleted)));

    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(EquipmentConfigurationGroupLink)] = ConfigurationGroups.Table,
        [typeof(EquipmentConfiguration)] = EquipmentConfigurationTable,
        [typeof(EquipmentConfigurationProperty)] = "dbo.EquipmentConfigurat_249080114",
        [typeof(EquipmentConfigurationPropertyAttribute)] = "dbo.EquipmentConfigurat_357063114",
        [typeof(EquipmentConfigurationStateMachine)] = "dbo.EquipmentConfigura_1508969645",
        [typeof(EquipmentGraphConfiguration)] = "dbo.EquipmentGraphConfi_992118705",
        [typeof(EquipmentGraphLinkConfiguration)] = "dbo.EquipmentGraphLinkC_636721155",
        [typeof(EquipmentGraphNodeConfiguration)] = "dbo.EquipmentGraphNodeC_964944686",
        [typeof(EquipmentGraphType)] = "dbo.EquipmentGraphType_1953376525",
        [typeof(EquipmentGroupConfiguration)] = EquipmentGroupConfigurationTable,
        [typeof(EquipmentLevel)] = "dbo.EquipmentLevel_Sie_1829947488",
        [typeof(EquipmentType)] = "dbo.EquipmentType_Siemen_12677547",
        [typeof(EquipmentTypeProperty)] = "dbo.EquipmentTypeProper_251537292",
        [typeof(EquipmentTypePropertyAttribute)] = "dbo.EquipmentTypePrope_1607259999",
        [typeof(EquipmentTypeStateMachine)] = "dbo.EquipmentTypeStateM_117284564"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(EquipmentConfiguration), nameof(EquipmentConfiguration.NId))] = true,
            [(typeof(EquipmentConfigurationProperty), nameof(EquipmentConfigurationProperty.NId))] = true,
            [(typeof(EquipmentConfigurationProperty), nameof(EquipmentConfigurationProperty.PropertyType))] = true,
            [(typeof(EquipmentConfigurationPropertyAttribute), nameof(EquipmentConfigurationPropertyAttribute.AttributeType))] = true,
            [(typeof(EquipmentConfigurationPropertyAttribute), nameof(EquipmentConfigurationPropertyAttribute.NId))] = true,
            [(typeof(EquipmentConfigurationStateMachine), nameof(EquipmentConfigurationStateMachine.StateMachineNId))] = true,
            [(typeof(EquipmentGraphConfiguration), nameof(EquipmentGraphConfiguration.NId))] = true,
            [(typeof(EquipmentGraphNodeConfiguration), nameof(EquipmentGraphNodeConfiguration.OffsetX))] = true,
            [(typeof(EquipmentGraphNodeConfiguration), nameof(EquipmentGraphNodeConfiguration.OffsetY))] = true,
            [(typeof(EquipmentGraphType), nameof(EquipmentGraphType.NId))] = true,
            [(typeof(EquipmentGroupConfiguration), nameof(EquipmentGroupConfiguration.NId))] = true,
            [(typeof(EquipmentLevel), nameof(EquipmentLevel.IsSystemDefined))] = true,
            [(typeof(EquipmentLevel), nameof(EquipmentLevel.Level))] = true,
            [(typeof(EquipmentLevel), nameof(EquipmentLevel.NId))] = true,
            [(typeof(EquipmentType), nameof(EquipmentType.NId))] = true,
            [(typeof(EquipmentTypeProperty), nameof(EquipmentTypeProperty.NId))] = true,
            [(typeof(EquipmentTypeProperty), nameof(EquipmentTypeProperty.PropertyType))] = true,
            [(typeof(EquipmentTypePropertyAttribute), nameof(EquipmentTypePropertyAttribute.AttributeType))] = true,
            [(typeof(EquipmentTypePropertyAttribute), nameof(EquipmentTypePropertyAttribute.NId))] = true,
            [(typeof(EquipmentTypeStateMachine), nameof(EquipmentTypeStateMachine.StateMachineNId))] = true
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(EquipmentConfiguration), nameof(EquipmentConfiguration.StateMachines))] = ToChildren(
                nameof(EquipmentConfigurationStateMachine.EquipmentConfiguration_Id),
                nameof(EquipmentConfigurationStateMachine.EquipmentConfiguration_IsDeleted)),
            [(typeof(EquipmentConfiguration), nameof(EquipmentConfiguration.EquipmentConfigurationProperties))] = ToChildren(
                nameof(EquipmentConfigurationProperty.EquipmentConfiguration_Id),
                nameof(EquipmentConfigurationProperty.EquipmentConfiguration_IsDeleted)),
            [(typeof(EquipmentType), nameof(EquipmentType.StateMachines))] = ToChildren(
                nameof(EquipmentTypeStateMachine.EquipmentType_Id),
                nameof(EquipmentTypeStateMachine.EquipmentType_IsDeleted)),
            [(typeof(EquipmentType), nameof(EquipmentType.EquipmentTypeProperties))] = ToChildren(
                nameof(EquipmentTypeProperty.EquipmentType_Id),
                nameof(EquipmentTypeProperty.EquipmentType_IsDeleted)),
            [(typeof(EquipmentConfigurationProperty), nameof(EquipmentConfigurationProperty.EquipmentConfiguration))] = ToParent(
                nameof(EquipmentConfigurationProperty.EquipmentConfiguration_Id), nameof(EquipmentConfigurationProperty.EquipmentConfiguration_IsDeleted)),
            [(typeof(EquipmentConfigurationProperty), nameof(EquipmentConfigurationProperty.EquipmentConfigurationPropertyAttributes))] = ToChildren(
                nameof(EquipmentConfigurationPropertyAttribute.EquipmentConfigurationProperty_Id), nameof(EquipmentConfigurationPropertyAttribute.EquipmentConfigurationProperty_IsDeleted)),
            [(typeof(EquipmentConfigurationPropertyAttribute), nameof(EquipmentConfigurationPropertyAttribute.EquipmentConfigurationProperty))] = ToParent(
                nameof(EquipmentConfigurationPropertyAttribute.EquipmentConfigurationProperty_Id), nameof(EquipmentConfigurationPropertyAttribute.EquipmentConfigurationProperty_IsDeleted)),
            [(typeof(EquipmentConfigurationStateMachine), nameof(EquipmentConfigurationStateMachine.EquipmentConfiguration))] = ToParent(
                nameof(EquipmentConfigurationStateMachine.EquipmentConfiguration_Id), nameof(EquipmentConfigurationStateMachine.EquipmentConfiguration_IsDeleted)),
            [(typeof(EquipmentGraphConfiguration), nameof(EquipmentGraphConfiguration.Type))] = ToParent(
                nameof(EquipmentGraphConfiguration.Type_Id), nameof(EquipmentGraphConfiguration.Type_IsDeleted)),
            [(typeof(EquipmentGraphLinkConfiguration), nameof(EquipmentGraphLinkConfiguration.Destination))] = ToParent(
                nameof(EquipmentGraphLinkConfiguration.Destination_Id), nameof(EquipmentGraphLinkConfiguration.Destination_IsDeleted)),
            [(typeof(EquipmentGraphLinkConfiguration), nameof(EquipmentGraphLinkConfiguration.Source))] = ToParent(
                nameof(EquipmentGraphLinkConfiguration.Source_Id), nameof(EquipmentGraphLinkConfiguration.Source_IsDeleted)),
            [(typeof(EquipmentGraphNodeConfiguration), nameof(EquipmentGraphNodeConfiguration.EquipmentGraphConfiguration))] = ToParent(
                nameof(EquipmentGraphNodeConfiguration.EquipmentGraphConfiguration_Id), nameof(EquipmentGraphNodeConfiguration.EquipmentGraphConfiguration_IsDeleted)),
            [(typeof(EquipmentTypeProperty), nameof(EquipmentTypeProperty.EquipmentType))] = ToParent(
                nameof(EquipmentTypeProperty.EquipmentType_Id), nameof(EquipmentTypeProperty.EquipmentType_IsDeleted)),
            [(typeof(EquipmentTypeProperty), nameof(EquipmentTypeProperty.EquipmentTypePropertyAttributes))] = ToChildren(
                nameof(EquipmentTypePropertyAttribute.EquipmentTypeProperty_Id), nameof(EquipmentTypePropertyAttribute.EquipmentTypeProperty_IsDeleted)),
            [(typeof(EquipmentTypePropertyAttribute), nameof(EquipmentTypePropertyAttribute.EquipmentTypeProperty))] = ToParent(
                nameof(EquipmentTypePropertyAttribute.EquipmentTypeProperty_Id), nameof(EquipmentTypePropertyAttribute.EquipmentTypeProperty_IsDeleted)),
            [(typeof(EquipmentTypeStateMachine), nameof(EquipmentTypeStateMachine.EquipmentType))] = ToParent(
                nameof(EquipmentTypeStateMachine.EquipmentType_Id), nameof(EquipmentTypeStateMachine.EquipmentType_IsDeleted))
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), Func<Navigate>> AssociationNavigations { get; } =
        new Dictionary<(Type, string), Func<Navigate>>
        {
            [(typeof(EquipmentConfiguration), nameof(EquipmentConfiguration.EquipmentGroupConfigurations))] = ConfigurationGroups.FromLeft,
            [(typeof(EquipmentGroupConfiguration), nameof(EquipmentGroupConfiguration.EquipmentConfigurations))] = ConfigurationGroups.FromRight
        };

    internal sealed class EquipmentConfigurationGroupLink
    {
        public Guid EquipmentConfiguration_Id { get; set; }

        public long? EquipmentConfiguration_IsDeleted { get; set; }

        public Guid EquipmentGroupConfiguration_Id { get; set; }

        public long? EquipmentGroupConfiguration_IsDeleted { get; set; }
    }
}
