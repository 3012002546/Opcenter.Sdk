namespace Opcenter.Sdk.OperationalData.Entitys.Types.MaterialIssuing_OP.Contracts;

/// <summary>
/// Represents the QuantityWithLotPotency value used by Opcenter.
/// </summary>
public class QuantityWithLotPotency
{
    /// <summary>
    /// The Opcenter QuantityValue input field.
    /// </summary>
    public decimal QuantityValue { get; set; }

    /// <summary>
    /// The Opcenter LotPotency input field.
    /// </summary>
    public decimal? LotPotency { get; set; }

    /// <summary>
    /// The Opcenter UoMNId input field. Maximum length: 255.
    /// </summary>
    public string? UoMNId { get; set; }

    /// <summary>
    /// The Opcenter LotDensity input field.
    /// </summary>
    public decimal? LotDensity { get; set; }
}
