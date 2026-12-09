namespace Opcenter.Sdk.OperationalData.Entitys.Types.PICore_OP.Contracts;

/// <summary>
/// Represents the ReferenceWorkOrderOperationMaterialRequirementExtendedParameterType value used by Opcenter.
/// </summary>
public class ReferenceWorkOrderOperationMaterialRequirementExtendedParameterType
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

    /// <summary>
    /// The Opcenter BoMNId input field. Maximum length: 255.
    /// </summary>
    public string? BoMNId { get; set; }

    /// <summary>
    /// The Opcenter BoMRevision input field. Maximum length: 128.
    /// </summary>
    public string? BoMRevision { get; set; }

    /// <summary>
    /// The Opcenter BoMItemNId input field. Maximum length: 255.
    /// </summary>
    public string? BoMItemNId { get; set; }

    /// <summary>
    /// The Opcenter Direction input field. Maximum length: 255.
    /// </summary>
    public string? Direction { get; set; }

    /// <summary>
    /// The Opcenter Usage input field. Maximum length: 255.
    /// </summary>
    public string? Usage { get; set; }

    /// <summary>
    /// The Opcenter EquipmentNId input field. Maximum length: 255.
    /// </summary>
    public string? EquipmentNId { get; set; }

    /// <summary>
    /// The Opcenter EquipmentGraphNId input field. Maximum length: 255.
    /// </summary>
    public string? EquipmentGraphNId { get; set; }

    /// <summary>
    /// The Opcenter FixedQuantity input field.
    /// </summary>
    public bool? FixedQuantity { get; set; }

    /// <summary>
    /// The Opcenter RequirementTag input field.
    /// </summary>
    public string? RequirementTag { get; set; }

    /// <summary>
    /// The Opcenter InspectionRequirements input field.
    /// </summary>
    public List<ReferenceWorkOrderOperationInspectionRequirementParameterType>? InspectionRequirements { get; set; }
}
