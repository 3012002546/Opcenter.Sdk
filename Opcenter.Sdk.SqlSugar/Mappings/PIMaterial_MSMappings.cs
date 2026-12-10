using Opcenter.Sdk.Librarys.PIMaterial_MS.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class PIMaterial_MSMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(PIMaterial_MaterialPropertyAttribute)] = "dbo.MaterialPropertyAtt_706115540"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(PIMaterial_MaterialPropertyAttribute), nameof(PIMaterial_MaterialPropertyAttribute.AttributeType))] = true,
            [(typeof(PIMaterial_MaterialPropertyAttribute), nameof(PIMaterial_MaterialPropertyAttribute.NId))] = true
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(PIMaterial_MaterialPropertyAttribute), nameof(PIMaterial_MaterialPropertyAttribute.MaterialProperty))] = ToParent(
                nameof(PIMaterial_MaterialPropertyAttribute.MaterialProperty_Id), nameof(PIMaterial_MaterialPropertyAttribute.MaterialProperty_IsDeleted))
        };
}
