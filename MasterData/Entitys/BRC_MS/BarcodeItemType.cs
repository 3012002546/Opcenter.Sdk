namespace Opcenter.Sdk.MasterData.Entitys.BRC_MS;

/// <summary>
/// Represents the Barcode item type.
/// </summary>
[OpcenterApp(OpcenterApps.Barcode)]
public class BarcodeItemType : Entity<BarcodeItemType>
{
    /// <summary>
    /// The natural key identifier of the Barcode item type. Maximum length: 255 Part of the logical key in
    /// the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Barcode item type.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Barcode item type.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Flag indicating whether the item type has been defined by the system or not.
    /// </summary>
    public bool? IsSystemDefault { get; set; }
}
