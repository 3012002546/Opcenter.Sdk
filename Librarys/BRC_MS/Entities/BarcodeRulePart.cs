using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.BRC_MS.Entities;

/// <summary>
/// Represents the various parts making up the Barcode rule.
/// </summary>
[OpcenterApp(OpcenterApps.Barcode)]
public class BarcodeRulePart : Entity<BarcodeRulePart>
{
    /// <summary>
    /// The natural key identifier of the Barcode rule part. Maximum length: 255
    /// </summary>
    public string? NId { get; set; }

    /// <summary>
    /// The name assigned to the Barcode rule part.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Represents the prefix of the Barcode rule part. Maximum length: 255
    /// </summary>
    public string? Prefix { get; set; }

    /// <summary>
    /// Additional information on the Barcode rule part.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Number representing the order of the single parts making up the Barcode rule.
    /// </summary>
    public int? Sequence { get; set; }

    /// <summary>
    /// Represents the entire Expression applied to the Barcode rule parts. Maximum length: 255
    /// </summary>
    public string? Expression { get; set; }

    /// <summary>
    /// Represents the suffix of the Barcode rule part. Maximum length: 255
    /// </summary>
    public string? Suffix { get; set; }

    /// <summary>
    /// Represents the natural identifier of the Barcode item type. Maximum length: 255
    /// </summary>
    public string? BarcodeItemTypeNId { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public BarcodeRule? BarcodeRule { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by BarcodeRule.
    /// </summary>
    public Guid? BarcodeRule_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related BarcodeRule used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? BarcodeRule_IsDeleted { get; set; }
}
