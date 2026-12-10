using Opcenter.Sdk.Librarys.Sampling_OP.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class Sampling_OPMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(Sample)] = "dbo.Sample_Siemens_Opce_108366506",
        [typeof(SampleResult)] = "dbo.SampleResult_Sieme_2054851575"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(Sample), nameof(Sample.NId))] = true
        };

    protected override IReadOnlySet<(Type Entity, string Property)> OwnedProperties { get; } =
        new HashSet<(Type, string)>
        {
            (typeof(Sample), nameof(Sample.Quantity)),
            (typeof(Sample), nameof(Sample.Status))
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(Sample), nameof(Sample.SampleResults))] = ToChildren(
                nameof(SampleResult.Sample_Id), nameof(SampleResult.Sample_IsDeleted)),
            [(typeof(SampleResult), nameof(SampleResult.Sample))] = ToParent(
                nameof(SampleResult.Sample_Id), nameof(SampleResult.Sample_IsDeleted))
        };
}
