using BRC_MS = Opcenter.Sdk.Librarys.BRC_MS.Entities;
using BRC_OP = Opcenter.Sdk.Librarys.BRC_OP.Entities;

namespace Opcenter.Sdk.Apps;

/// <summary>
/// Entity sets published by the Barcode App.
/// </summary>
public static class BarcodeApp
{
    /// <summary>
    /// Queries the BarcodeHistory entity set.
    /// </summary>
    public static ODataEntitySet<BRC_OP.BarcodeHistory> BarcodeHistories { get; } = new(OpcenterApps.Barcode, nameof(BRC_OP.BarcodeHistory));

    /// <summary>
    /// Queries the BarcodeItemType entity set.
    /// </summary>
    public static ODataEntitySet<BRC_MS.BarcodeItemType> BarcodeItemTypes { get; } = new(OpcenterApps.Barcode, nameof(BRC_MS.BarcodeItemType));

    /// <summary>
    /// Queries the BarcodeRulePart entity set.
    /// </summary>
    public static ODataEntitySet<BRC_MS.BarcodeRulePart> BarcodeRuleParts { get; } = new(OpcenterApps.Barcode, nameof(BRC_MS.BarcodeRulePart));

    /// <summary>
    /// Queries the BarcodeRule entity set.
    /// </summary>
    public static ODataEntitySet<BRC_MS.BarcodeRule> BarcodeRules { get; } = new(OpcenterApps.Barcode, nameof(BRC_MS.BarcodeRule));

    /// <summary>
    /// Queries the ValidationCheckHistory entity set.
    /// </summary>
    public static ODataEntitySet<BRC_OP.ValidationCheckHistory> ValidationCheckHistories { get; } = new(OpcenterApps.Barcode, nameof(BRC_OP.ValidationCheckHistory));
}
