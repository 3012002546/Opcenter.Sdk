namespace Opcenter.Sdk.OperationalData.Entitys.Types.PIOrder_OP.Contracts;

/// <summary>
/// Represents the OrderMaterialItemParameterType value used by Opcenter.
/// </summary>
public class OrderMaterialItemParameterType
{
    /// <summary>
    /// The Opcenter MaterialNId input field. Maximum length: 255.
    /// </summary>
    public string MaterialNId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter MaterialRevision input field. Maximum length: 128.
    /// </summary>
    public string? MaterialRevision { get; set; }

    /// <summary>
    /// The Opcenter Quantity input field.
    /// </summary>
    public global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.QuantityParameterType? Quantity { get; set; }

    /// <summary>
    /// The Opcenter Sequence input field.
    /// </summary>
    public int? Sequence { get; set; }

    /// <summary>
    /// The Opcenter Usage input field. Maximum length: 255.
    /// </summary>
    public string? Usage { get; set; }

    /// <summary>
    /// The Opcenter Direction input field. Maximum length: 255.
    /// </summary>
    public string? Direction { get; set; }

    /// <summary>
    /// The Opcenter FixedQuantity input field.
    /// </summary>
    public bool? FixedQuantity { get; set; }

    /// <summary>
    /// The Opcenter RequirementTag input field.
    /// </summary>
    public string? RequirementTag { get; set; }

    /// <summary>
    /// The Opcenter OperationNId input field. Maximum length: 255.
    /// </summary>
    public string? OperationNId { get; set; }

    /// <summary>
    /// The Opcenter OperationRevision input field. Maximum length: 128.
    /// </summary>
    public string? OperationRevision { get; set; }
}
