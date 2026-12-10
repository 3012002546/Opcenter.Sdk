using Opcenter.Sdk.Librarys.Scale_MS.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class Scale_MSMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(Scale_ScaleRangeConfiguration)] = "dbo.ScaleRangeConfigura_263711482"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(Scale_ScaleRangeConfiguration), nameof(Scale_ScaleRangeConfiguration.MaxValue))] = true,
            [(typeof(Scale_ScaleRangeConfiguration), nameof(Scale_ScaleRangeConfiguration.MinValue))] = true,
            [(typeof(Scale_ScaleRangeConfiguration), nameof(Scale_ScaleRangeConfiguration.Precision))] = true
        };
}
