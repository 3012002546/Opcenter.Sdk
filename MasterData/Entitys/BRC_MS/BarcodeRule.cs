namespace Opcenter.Sdk.MasterData.Entitys.BRC_MS;

/// <summary>
/// Represents a single expression which validates a Barcode.
/// </summary>
[OpcenterApp(OpcenterApps.Barcode)]
public class BarcodeRule : Entity<BarcodeRule>
{
    /// <summary>
    /// The natural key identifier of the Barcode rule. Maximum length: 255
    /// </summary>
    public string? NId { get; set; }

    /// <summary>
    /// The name assigned to the Barcode rule.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Barcode rule.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Represents the regular expression used to validate the Barcode. Maximum length: 2500
    /// </summary>
    public string? RuleExpression { get; set; }

    /// <summary>
    /// The Opcenter BarcodeRulePart field.
    /// </summary>
    public List<BarcodeRulePart>? BarcodeRulePart { get; set; }
}
