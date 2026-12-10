using Opcenter.Sdk.Librarys.ES_MS.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class ES_MSMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(ScenarioConfiguration)] = "dbo.ScenarioConfiguratio_62915315",
        [typeof(SignatureConfiguration)] = "dbo.SignatureConfigurat_617861587"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(ScenarioConfiguration), nameof(ScenarioConfiguration.IsCurrent))] = true,
            [(typeof(ScenarioConfiguration), nameof(ScenarioConfiguration.NId))] = true,
            [(typeof(ScenarioConfiguration), nameof(ScenarioConfiguration.ValidationPolicy))] = true,
            [(typeof(SignatureConfiguration), nameof(SignatureConfiguration.Index))] = true
        };

    protected override IReadOnlySet<(Type Entity, string Property)> OwnedProperties { get; } =
        new HashSet<(Type, string)>
        {
            (typeof(SignatureConfiguration), nameof(SignatureConfiguration.Signer))
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(ScenarioConfiguration), nameof(ScenarioConfiguration.SignatureConfigurations))] = ToChildren(
                nameof(SignatureConfiguration.ScenarioConfiguration_Id), nameof(SignatureConfiguration.ScenarioConfiguration_IsDeleted)),
            [(typeof(SignatureConfiguration), nameof(SignatureConfiguration.ScenarioConfiguration))] = ToParent(
                nameof(SignatureConfiguration.ScenarioConfiguration_Id), nameof(SignatureConfiguration.ScenarioConfiguration_IsDeleted))
        };
}
