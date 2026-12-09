namespace Opcenter.Sdk.Apps.MaterialIssuing.Contracts;

/// <summary>
/// No description provided
/// </summary>
public class MTUforPreparation
{
    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string MTUNId { get; set; } = string.Empty;

    /// <summary>
    /// -
    /// </summary>
    public global::Opcenter.Sdk.Librarys.UDM_RF.Contracts.QuantityParameterType? Quantity { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string MaterialNId { get; set; } = string.Empty;

    /// <summary>
    /// -
    /// </summary>
    public decimal? LotPotency { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public decimal? LotDensity { get; set; }
}
