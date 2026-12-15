using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.BRC_OP.Entities;

/// <summary>
/// Represents the validation of each rule applied to the Barcode.
/// </summary>
[OpcenterApp(OpcenterApps.Barcode)]
public class ValidationCheckHistory : Entity<ValidationCheckHistory>
{
    /// <summary>
    /// The natural key identifier of the Barcode rule. Maximum length: 255
    /// </summary>
    public string? BarcodeRuleNId { get; set; }

    /// <summary>
    /// Represents the regular expression validating the Barcode. Maximum length: 2500
    /// </summary>
    public string? RuleExpression { get; set; }

    /// <summary>
    /// Indicates when the rule has been validated.
    /// </summary>
    public DateTimeOffset? Timestamp { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public BarcodeHistory? BarcodeHistory { get; set; }

    /// <summary>
    /// Flag indicating whether the Barcode matches the expression or not.
    /// </summary>
    public bool? IsValid { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by BarcodeHistory.
    /// </summary>
    public Guid? BarcodeHistory_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related BarcodeHistory used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? BarcodeHistory_IsDeleted { get; set; }
}
