using Opcenter.Sdk.Librarys.PIEquipment_MS.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class PIEquipment_MSMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(PIEquipment_MaterialBehaviorType)] = "dbo.MaterialBehaviorTy_1366853636"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(PIEquipment_MaterialBehaviorType), nameof(PIEquipment_MaterialBehaviorType.NId))] = true
        };
}
