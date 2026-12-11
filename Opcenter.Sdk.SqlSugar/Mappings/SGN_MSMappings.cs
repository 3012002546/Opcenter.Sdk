using Opcenter.Sdk.Librarys.SGN_MS.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class SGN_MSMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(HostSignalRuleRuntimeStatus)] = "dbo.HostSignalRuleRunt_1744676118",
        [typeof(SignalRule)] = "dbo.SignalRule_Siemens_1801878985",
        [typeof(SignalRuleConfiguration)] = "dbo.SignalRuleConfigur_1136630605",
        [typeof(SignalRuleTemplate)] = "dbo.SignalRuleTemplate__142328303"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(SignalRule), nameof(SignalRule.ExecutionMode))] = true,
            [(typeof(SignalRule), nameof(SignalRule.IsCurrent))] = true,
            [(typeof(SignalRule), nameof(SignalRule.NId))] = true,
            [(typeof(SignalRuleTemplate), nameof(SignalRuleTemplate.NId))] = true
        };

    protected override IReadOnlySet<(Type Entity, string Property)> OwnedProperties { get; } =
        new HashSet<(Type, string)>
        {
            (typeof(SignalRule), nameof(SignalRule.ConfigurationStatus))
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(SignalRule), nameof(SignalRule.HostSignalRuleRuntimeStatuses))] = ToChildren(
                nameof(HostSignalRuleRuntimeStatus.SignalRule_Id),
                nameof(HostSignalRuleRuntimeStatus.SignalRule_IsDeleted)),
            [(typeof(HostSignalRuleRuntimeStatus), nameof(HostSignalRuleRuntimeStatus.SignalRule))] = ToParent(
                nameof(HostSignalRuleRuntimeStatus.SignalRule_Id), nameof(HostSignalRuleRuntimeStatus.SignalRule_IsDeleted)),
            [(typeof(SignalRule), nameof(SignalRule.SignalRuleConfigurations))] = ToChildren(
                nameof(SignalRuleConfiguration.SignalRule_Id), nameof(SignalRuleConfiguration.SignalRule_IsDeleted)),
            [(typeof(SignalRuleConfiguration), nameof(SignalRuleConfiguration.SignalRule))] = ToParent(
                nameof(SignalRuleConfiguration.SignalRule_Id), nameof(SignalRuleConfiguration.SignalRule_IsDeleted))
        };
}
