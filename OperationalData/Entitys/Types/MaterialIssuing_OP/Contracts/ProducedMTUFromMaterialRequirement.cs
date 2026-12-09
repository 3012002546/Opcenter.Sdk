namespace Opcenter.Sdk.OperationalData.Entitys.Types.MaterialIssuing_OP.Contracts;

/// <summary>
/// Represents the ProducedMTUFromMaterialRequirement value used by Opcenter.
/// </summary>
public class ProducedMTUFromMaterialRequirement
{
    /// <summary>
    /// The Opcenter MaterialNId input field. Maximum length: 255.
    /// </summary>
    public string MaterialNId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter Quantity input field.
    /// </summary>
    public decimal? Quantity { get; set; }

    /// <summary>
    /// The Opcenter EquipmentNId input field. Maximum length: 255.
    /// </summary>
    public string? EquipmentNId { get; set; }

    /// <summary>
    /// The Opcenter MaterialLotNId input field. Maximum length: 255.
    /// </summary>
    public string? MaterialLotNId { get; set; }

    /// <summary>
    /// The Opcenter UoMNId input field. Maximum length: 255.
    /// </summary>
    public string UoMNId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter MaterialRevision input field. Maximum length: 255.
    /// </summary>
    public string? MaterialRevision { get; set; }

    /// <summary>
    /// The Opcenter Sequence input field.
    /// </summary>
    public int? Sequence { get; set; }

    /// <summary>
    /// The Opcenter Usage input field. Maximum length: 255.
    /// </summary>
    public string? Usage { get; set; }

    /// <summary>
    /// The Opcenter MaterialName input field. Maximum length: 255.
    /// </summary>
    public string? MaterialName { get; set; }
}
