namespace Opcenter.Sdk.OperationalData.Entitys.BRC_OP;

/// <summary>
/// Represents the history of a single Barcode reading.
/// </summary>
[OpcenterApp(OpcenterApps.Barcode)]
public class BarcodeHistory : Entity<BarcodeHistory>
{
    /// <summary>
    /// Represents the scanned Barcode. Maximum length: 2000
    /// </summary>
    public string? Barcode { get; set; }

    /// <summary>
    /// User who performs the operation. Maximum length: 255
    /// </summary>
    public string? User { get; set; }

    /// <summary>
    /// Indicates when the barcode has been read.
    /// </summary>
    public DateTimeOffset Timestamp { get; set; }

    /// <summary>
    /// The Opcenter ValidationCheckHistory field.
    /// </summary>
    public List<ValidationCheckHistory>? ValidationCheckHistory { get; set; }
}
