using Opcenter.Sdk.Librarys.LBM_MS.Entities;
using global::SqlSugar;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class LBM_MSMappings : StandardEntityMappings
{
    private const string LabelTemplateTable = "dbo.LabelTemplate_Siem_1509653374";
    private const string LabelPrinterTable = "dbo.LabelPrinter_Sieme_2074202076";

    private static readonly AssociationTable TemplatePrinters = new(
        typeof(LabelTemplatePrinterLink),
        "dbo.LabelPrinter-To-La_1567089912",
        new(LabelTemplateTable,
            nameof(LabelTemplatePrinterLink.LabelTemplate_Id),
            nameof(LabelTemplatePrinterLink.LabelTemplate_IsDeleted)),
        new(LabelPrinterTable,
            nameof(LabelTemplatePrinterLink.LabelPrinter_Id),
            nameof(LabelTemplatePrinterLink.LabelPrinter_IsDeleted)));

    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(LabelTemplatePrinterLink)] = TemplatePrinters.Table,
        [typeof(LabelPrinter)] = LabelPrinterTable,
        [typeof(LabelTag)] = "dbo.LabelTag_Siemens_S_1896160081",
        [typeof(LabelTemplate)] = LabelTemplateTable,
        [typeof(LabelType)] = "dbo.LabelType_Siemens_S_242164393"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(LabelPrinter), nameof(LabelPrinter.LabelingSystem))] = true,
            [(typeof(LabelPrinter), nameof(LabelPrinter.NId))] = true,
            [(typeof(LabelTag), nameof(LabelTag.NId))] = true,
            [(typeof(LabelTemplate), nameof(LabelTemplate.Encoding))] = true,
            [(typeof(LabelTemplate), nameof(LabelTemplate.IsDefault))] = true,
            [(typeof(LabelTemplate), nameof(LabelTemplate.NId))] = true,
            [(typeof(LabelType), nameof(LabelType.NId))] = true
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(LabelPrinter), nameof(LabelPrinter.LabelTemplate))] = ToChildren(
                nameof(LabelTemplate.DefaultLabelPrinter_Id), nameof(LabelTemplate.DefaultLabelPrinter_IsDeleted)),
            [(typeof(LabelTag), nameof(LabelTag.LabelType))] = ToParent(
                nameof(LabelTag.LabelType_Id), nameof(LabelTag.LabelType_IsDeleted)),
            [(typeof(LabelTemplate), nameof(LabelTemplate.DefaultLabelPrinter))] = ToParent(
                nameof(LabelTemplate.DefaultLabelPrinter_Id), nameof(LabelTemplate.DefaultLabelPrinter_IsDeleted)),
            [(typeof(LabelTemplate), nameof(LabelTemplate.LabelType))] = ToParent(
                nameof(LabelTemplate.LabelType_Id), nameof(LabelTemplate.LabelType_IsDeleted)),
            [(typeof(LabelType), nameof(LabelType.LabelTags))] = ToChildren(
                nameof(LabelTag.LabelType_Id), nameof(LabelTag.LabelType_IsDeleted)),
            [(typeof(LabelType), nameof(LabelType.LabelTemplates))] = ToChildren(
                nameof(LabelTemplate.LabelType_Id), nameof(LabelTemplate.LabelType_IsDeleted))
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), Func<Navigate>> AssociationNavigations { get; } =
        new Dictionary<(Type, string), Func<Navigate>>
        {
            [(typeof(LabelTemplate), nameof(LabelTemplate.LabelPrinter))] = TemplatePrinters.FromLeft
        };

    private sealed class LabelTemplatePrinterLink
    {
        public Guid LabelTemplate_Id { get; set; }

        public long? LabelTemplate_IsDeleted { get; set; }

        public Guid LabelPrinter_Id { get; set; }

        public long? LabelPrinter_IsDeleted { get; set; }
    }
}
