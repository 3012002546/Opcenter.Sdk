using Opcenter.Sdk.Librarys.Configuration_RF.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class Configuration_RFMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(ConfigurationAppDomain)] = "dbo.ConfigurationAppDom_384729938",
        [typeof(ConfigurationKey)] = "dbo.ConfigurationKey_S_1328015939",
        [typeof(ConfigurationKeyMultiValue)] = "dbo.ConfigurationKeyMu_1193826578"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(ConfigurationAppDomain), nameof(ConfigurationAppDomain.NId))] = true,
            [(typeof(ConfigurationKey), nameof(ConfigurationKey.NId))] = true,
            [(typeof(ConfigurationKeyMultiValue), nameof(ConfigurationKeyMultiValue.NId))] = true
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(ConfigurationKey), nameof(ConfigurationKey.ConfigurationAppDomain))] = ToParent(
                nameof(ConfigurationKey.ConfigurationAppDomain_Id), nameof(ConfigurationKey.ConfigurationAppDomain_IsDeleted)),
            [(typeof(ConfigurationKeyMultiValue), nameof(ConfigurationKeyMultiValue.ConfigurationKey))] = ToParent(
                nameof(ConfigurationKeyMultiValue.ConfigurationKey_Id), nameof(ConfigurationKeyMultiValue.ConfigurationKey_IsDeleted))
        };
}
