using Opcenter.Sdk.Librarys.CT_MS.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class CT_MSMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(ControlSystemStatusMapping)] = "dbo.ControlSystemStatu_1023436242"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(ControlSystemStatusMapping), nameof(ControlSystemStatusMapping.NId))] = true
        };
}
