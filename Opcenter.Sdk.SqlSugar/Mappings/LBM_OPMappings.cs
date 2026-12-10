using Opcenter.Sdk.Librarys.LBM_OP.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class LBM_OPMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(LabelPrintHistory)] = "dbo.LabelPrintHistory_S_743991775",
        [typeof(LabelPrintHistoryTag)] = "dbo.LabelPrintHistoryTa_877143945"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(LabelPrintHistory), nameof(LabelPrintHistory.LabelPrinterId))] = true,
            [(typeof(LabelPrintHistory), nameof(LabelPrintHistory.LabelPrinterLabelingSystem))] = true,
            [(typeof(LabelPrintHistory), nameof(LabelPrintHistory.LabelTemplateEncoding))] = true,
            [(typeof(LabelPrintHistory), nameof(LabelPrintHistory.LabelTemplateId))] = true,
            [(typeof(LabelPrintHistory), nameof(LabelPrintHistory.LabelTypeId))] = true,
            [(typeof(LabelPrintHistory), nameof(LabelPrintHistory.NoOfCopies))] = true,
            [(typeof(LabelPrintHistory), nameof(LabelPrintHistory.Timestamp))] = true
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(LabelPrintHistory), nameof(LabelPrintHistory.LabelPrintHistoryTags))] = ToChildren(
                nameof(LabelPrintHistoryTag.LabelPrintHistory_Id), nameof(LabelPrintHistoryTag.LabelPrintHistory_IsDeleted)),
            [(typeof(LabelPrintHistoryTag), nameof(LabelPrintHistoryTag.LabelPrintHistory))] = ToParent(
                nameof(LabelPrintHistoryTag.LabelPrintHistory_Id), nameof(LabelPrintHistoryTag.LabelPrintHistory_IsDeleted))
        };
}
