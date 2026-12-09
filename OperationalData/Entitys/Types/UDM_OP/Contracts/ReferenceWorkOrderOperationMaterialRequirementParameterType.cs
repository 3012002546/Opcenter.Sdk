namespace Opcenter.Sdk.OperationalData.Entitys.Types.UDM_OP.Contracts;

/// <summary>
/// Represents the ReferenceWorkOrderOperationMaterialRequirementParameterType value used by Opcenter.
/// </summary>
public class ReferenceWorkOrderOperationMaterialRequirementParameterType
{
    /// <summary>
    /// The Opcenter MaterialGroupNId input field. Maximum length: 255.
    /// </summary>
    public string? MaterialGroupNId { get; set; }

    /// <summary>
    /// The Opcenter MaterialNId input field. Maximum length: 255.
    /// </summary>
    public string? MaterialNId { get; set; }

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
}
