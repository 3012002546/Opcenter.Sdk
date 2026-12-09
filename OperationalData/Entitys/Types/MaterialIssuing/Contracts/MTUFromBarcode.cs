namespace Opcenter.Sdk.OperationalData.Entitys.Types.MaterialIssuing.Contracts;

/// <summary>
/// No description provided
/// </summary>
public class MTUFromBarcode
{
    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? MaterialLotNId { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? MTUUoM { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? MTUNId { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public decimal? MTUQty { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? MaterialNId { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public decimal? LotPotency { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public decimal? LotDensity { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? MaterialRevision { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public Guid? MTUId { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? EquipmentNId { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? MTUStatus { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? MaterialLotStatus { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? MaterialName { get; set; }
}
