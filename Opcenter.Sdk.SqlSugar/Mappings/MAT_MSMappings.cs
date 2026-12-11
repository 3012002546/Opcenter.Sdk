using Opcenter.Sdk.Librarys.MAT_MS.Entities;
using global::SqlSugar;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class MAT_MSMappings : StandardEntityMappings
{
    private const string MaterialTable = "dbo.Material_Siemens_Si_170253665";
    private const string MaterialGroupTable = "dbo.MaterialGroup_Siem_2035655829";

    private static readonly AssociationTable MaterialGroups = new(
        typeof(MaterialGroupLink),
        "dbo.Material-To-Materia_299161986",
        new(MaterialTable, nameof(MaterialGroupLink.Material_Id), nameof(MaterialGroupLink.Material_IsDeleted)),
        new(MaterialGroupTable, nameof(MaterialGroupLink.MaterialGroup_Id), nameof(MaterialGroupLink.MaterialGroup_IsDeleted)));

    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(Material)] = MaterialTable,
        [typeof(MaterialGroup)] = MaterialGroupTable,
        [typeof(MaterialGroupLink)] = MaterialGroups.Table,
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
            [(typeof(MaterialTemplate), nameof(MaterialTemplate.Properties))] = ToChildren(
                nameof(MaterialTemplateProperty.MaterialTemplate_Id),
                nameof(MaterialTemplateProperty.MaterialTemplate_IsDeleted)),
            [(typeof(Material), nameof(Material.Properties))] = ToChildren(
                nameof(MaterialProperty.Material_Id), nameof(MaterialProperty.Material_IsDeleted)),
            [(typeof(MaterialProperty), nameof(MaterialProperty.Material))] = ToParent(
                nameof(MaterialProperty.Material_Id), nameof(MaterialProperty.Material_IsDeleted)),
            [(typeof(MaterialTemplateProperty), nameof(MaterialTemplateProperty.MaterialTemplate))] = ToParent(
                nameof(MaterialTemplateProperty.MaterialTemplate_Id), nameof(MaterialTemplateProperty.MaterialTemplate_IsDeleted))
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), Func<Navigate>> AssociationNavigations { get; } =
        new Dictionary<(Type, string), Func<Navigate>>
        {
            [(typeof(Material), nameof(Material.MaterialGroups))] = MaterialGroups.FromLeft,
            [(typeof(MaterialGroup), nameof(MaterialGroup.Materials))] = MaterialGroups.FromRight
        };

    private sealed class MaterialGroupLink
    {
        public Guid Material_Id { get; set; }

        public long? Material_IsDeleted { get; set; }

        public Guid MaterialGroup_Id { get; set; }

        public long? MaterialGroup_IsDeleted { get; set; }
    }
}
