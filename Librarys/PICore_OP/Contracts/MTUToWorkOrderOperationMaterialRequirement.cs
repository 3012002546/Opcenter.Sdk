namespace Opcenter.Sdk.Librarys.PICore_OP.Contracts;

/// <summary>
/// Represents the MTUToWorkOrderOperationMaterialRequirement value used by Opcenter.
/// </summary>
public class MTUToWorkOrderOperationMaterialRequirement
{
    /// <summary>
    /// The Opcenter MTUNId input field. Maximum length: 255.
    /// </summary>
    public string? MTUNId { get; set; }

    /// <summary>
    /// The Opcenter MaterialLotNId input field. Maximum length: 255.
    /// </summary>
    public string? MaterialLotNId { get; set; }

    /// <summary>
    /// The Opcenter Quantity input field.
    /// </summary>
    public decimal? Quantity { get; set; }

    /// <summary>
    /// The Opcenter UoMNId input field. Maximum length: 255.
    /// </summary>
    public string? UoMNId { get; set; }

    /// <summary>
    /// The Opcenter EquipmentNId input field. Maximum length: 255.
    /// </summary>
    public string? EquipmentNId { get; set; }
}
