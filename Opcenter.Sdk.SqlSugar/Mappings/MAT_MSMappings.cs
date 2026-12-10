using Opcenter.Sdk.Librarys.MAT_MS.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class MAT_MSMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(Material)] = "dbo.Material_Siemens_Si_170253665",
        [typeof(MaterialGroup)] = "dbo.MaterialGroup_Siem_2035655829",
        [typeof(MaterialProperty)] = "dbo.MaterialProperty_S_1277555573",
        [typeof(MaterialTemplate)] = "dbo.MaterialTemplate_Si_324870838",
        [typeof(MaterialTemplateProperty)] = "dbo.MaterialTemplatePr_1803757793"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(Material), nameof(Material.IsCurrent))] = true,
            [(typeof(Material), nameof(Material.NId))] = true,
            [(typeof(Material), nameof(Material.UId))] = true,
            [(typeof(MaterialGroup), nameof(MaterialGroup.NId))] = true,
            [(typeof(MaterialProperty), nameof(MaterialProperty.NId))] = true,
            [(typeof(MaterialProperty), nameof(MaterialProperty.PropertyType))] = true,
            [(typeof(MaterialTemplate), nameof(MaterialTemplate.IsDefault))] = true,
            [(typeof(MaterialTemplate), nameof(MaterialTemplate.NId))] = true,
            [(typeof(MaterialTemplateProperty), nameof(MaterialTemplateProperty.NId))] = true,
            [(typeof(MaterialTemplateProperty), nameof(MaterialTemplateProperty.PropertyType))] = true
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(MaterialProperty), nameof(MaterialProperty.Material))] = ToParent(
                nameof(MaterialProperty.Material_Id), nameof(MaterialProperty.Material_IsDeleted)),
            [(typeof(MaterialTemplateProperty), nameof(MaterialTemplateProperty.MaterialTemplate))] = ToParent(
                nameof(MaterialTemplateProperty.MaterialTemplate_Id), nameof(MaterialTemplateProperty.MaterialTemplate_IsDeleted))
        };
}
