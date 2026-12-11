using Opcenter.Sdk.Librarys.ALG_OP.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class ALG_OPMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(ApplicationLog)] = "dbo.ApplicationLog_Siem_951552328",
        [typeof(ApplicationLogParameters)] = "dbo.ApplicationLogParam_392457844",
        [typeof(RuleExecution)] = "dbo.RuleExecution_Siem_1167481574"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(ApplicationLog), nameof(ApplicationLog.CorrelationId))] = true,
            [(typeof(ApplicationLog), nameof(ApplicationLog.MessageId))] = true,
            [(typeof(ApplicationLog), nameof(ApplicationLog.Timestamp))] = true,
            [(typeof(ApplicationLogParameters), nameof(ApplicationLogParameters.ParameterKey))] = true
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(ApplicationLog), nameof(ApplicationLog.ApplicationLogParameters))] = ToChildren(
                nameof(ApplicationLogParameters.ApplicationLog_Id),
                nameof(ApplicationLogParameters.ApplicationLog_IsDeleted)),
            [(typeof(ApplicationLogParameters), nameof(ApplicationLogParameters.ApplicationLog))] = ToParent(
                nameof(ApplicationLogParameters.ApplicationLog_Id), nameof(ApplicationLogParameters.ApplicationLog_IsDeleted))
        };
}
