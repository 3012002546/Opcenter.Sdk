using Opcenter.Sdk.Librarys.ALG_MS.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class ALG_MSMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(CleaningCondition)] = "dbo.CleaningCondition_S_477219377",
        [typeof(Rule)] = "dbo.Rule_Siemens_Simati_820458181",
        [typeof(Schedule)] = "dbo.Schedule_Siemens_S_1790993127"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(CleaningCondition), nameof(CleaningCondition.NId))] = true,
            [(typeof(Rule), nameof(Rule.NId))] = true,
            [(typeof(Schedule), nameof(Schedule.NId))] = true,
            [(typeof(Schedule), nameof(Schedule.StartDate))] = true
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(CleaningCondition), nameof(CleaningCondition.Rule))] = ToParent(
                nameof(CleaningCondition.Rule_Id), nameof(CleaningCondition.Rule_IsDeleted)),
            [(typeof(Rule), nameof(Rule.CleaningCondition))] = ToChildren(
                nameof(CleaningCondition.Rule_Id), nameof(CleaningCondition.Rule_IsDeleted)),
            [(typeof(Rule), nameof(Rule.Schedule))] = ToChildren(
                nameof(Schedule.Rule_Id), nameof(Schedule.Rule_IsDeleted)),
            [(typeof(Schedule), nameof(Schedule.Rule))] = ToParent(
                nameof(Schedule.Rule_Id), nameof(Schedule.Rule_IsDeleted))
        };
}
