using Opcenter.Sdk.Librarys.Scale_OP.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class Scale_OPMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(Scale_ScaleRange)] = "dbo.ScaleRange_Siemens__147131923"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(Scale_ScaleRange), nameof(Scale_ScaleRange.MaxValue))] = true,
            [(typeof(Scale_ScaleRange), nameof(Scale_ScaleRange.MinValue))] = true,
            [(typeof(Scale_ScaleRange), nameof(Scale_ScaleRange.Precision))] = true
        };
}
