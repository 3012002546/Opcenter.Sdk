using LBM_MS = Opcenter.Sdk.Librarys.LBM_MS.Entities;
using LBM_OP = Opcenter.Sdk.Librarys.LBM_OP.Entities;

namespace Opcenter.Sdk.Apps;

/// <summary>
/// Entity sets published by the Label App.
/// </summary>
public static class LabelApp
{
    /// <summary>
    /// Queries the LabelPrinter entity set.
    /// </summary>
    public static ODataEntitySet<LBM_MS.LabelPrinter> LabelPrinters { get; } = new(OpcenterApps.Label, nameof(LBM_MS.LabelPrinter));

    /// <summary>
    /// Queries the LabelPrintHistory entity set.
    /// </summary>
    public static ODataEntitySet<LBM_OP.LabelPrintHistory> LabelPrintHistories { get; } = new(OpcenterApps.Label, nameof(LBM_OP.LabelPrintHistory));

    /// <summary>
    /// Queries the LabelPrintHistoryTag entity set.
    /// </summary>
    public static ODataEntitySet<LBM_OP.LabelPrintHistoryTag> LabelPrintHistoryTags { get; } = new(OpcenterApps.Label, nameof(LBM_OP.LabelPrintHistoryTag));

    /// <summary>
    /// Queries the LabelTag entity set.
    /// </summary>
    public static ODataEntitySet<LBM_MS.LabelTag> LabelTags { get; } = new(OpcenterApps.Label, nameof(LBM_MS.LabelTag));

    /// <summary>
    /// Queries the LabelTemplate entity set.
    /// </summary>
    public static ODataEntitySet<LBM_MS.LabelTemplate> LabelTemplates { get; } = new(OpcenterApps.Label, nameof(LBM_MS.LabelTemplate));

    /// <summary>
    /// Queries the LabelType entity set.
    /// </summary>
    public static ODataEntitySet<LBM_MS.LabelType> LabelTypes { get; } = new(OpcenterApps.Label, nameof(LBM_MS.LabelType));
}
