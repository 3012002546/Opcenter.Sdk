namespace Opcenter.Sdk.OperationalData.Entitys.Types.PIOrder_OP.Contracts;

/// <summary>
/// Represents the OrderParameterType value used by Opcenter.
/// </summary>
public class OrderParameterType
{
    /// <summary>
    /// The Opcenter ActualEndTime input field.
    /// </summary>
    public DateTimeOffset? ActualEndTime { get; set; }

    /// <summary>
    /// The Opcenter ActualStartTime input field.
    /// </summary>
    public DateTimeOffset? ActualStartTime { get; set; }

    /// <summary>
    /// The Opcenter Description input field. Maximum length: 512.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The Opcenter EquipmentNId input field. Maximum length: 255.
    /// </summary>
    public string? EquipmentNId { get; set; }

    /// <summary>
    /// The Opcenter MaterialNId input field. Maximum length: 255.
    /// </summary>
    public string? MaterialNId { get; set; }

    /// <summary>
    /// The Opcenter MaterialRevision input field. Maximum length: 128.
    /// </summary>
    public string? MaterialRevision { get; set; }

    /// <summary>
    /// The Opcenter Name input field. Maximum length: 255.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The Opcenter NId input field. Maximum length: 255.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter PlannedEndTime input field.
    /// </summary>
    public DateTimeOffset? PlannedEndTime { get; set; }

    /// <summary>
    /// The Opcenter PlannedStartTime input field.
    /// </summary>
    public DateTimeOffset? PlannedStartTime { get; set; }

    /// <summary>
    /// The Opcenter OrderOperations input field.
    /// </summary>
    public List<OrderOperationParameterType>? OrderOperations { get; set; }

    /// <summary>
    /// The Opcenter Quantity input field.
    /// </summary>
    public global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.QuantityParameterType? Quantity { get; set; }

    /// <summary>
    /// The Opcenter StateMachineNId input field. Maximum length: 255.
    /// </summary>
    public string? StateMachineNId { get; set; }

    /// <summary>
    /// The Opcenter OrderUserFields input field.
    /// </summary>
    public List<global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.UserFieldParameterType>? OrderUserFields { get; set; }

    /// <summary>
    /// The Opcenter Type input field. Maximum length: 255.
    /// </summary>
    public string? Type { get; set; }

    /// <summary>
    /// The Opcenter BoMNId input field. Maximum length: 255.
    /// </summary>
    public string? BoMNId { get; set; }

    /// <summary>
    /// The Opcenter BoMRevision input field. Maximum length: 128.
    /// </summary>
    public string? BoMRevision { get; set; }

    /// <summary>
    /// The Opcenter MaterialItems input field.
    /// </summary>
    public List<OrderMaterialItemParameterType>? MaterialItems { get; set; }
}
