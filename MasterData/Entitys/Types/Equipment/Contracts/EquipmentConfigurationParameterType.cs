namespace Opcenter.Sdk.MasterData.Entitys.Types.Equipment.Contracts;

/// <summary>
/// Use this parameter type when you want to retrieve the list of Equipment Configurations.
/// </summary>
public class EquipmentConfigurationParameterType
{
    /// <summary>
    /// The natural identifier of the Equipment Configuration. Maximum length: 255
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name of the Equipment Configuration. Maximum length: 255
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Equipment Configuration. Maximum length: 255
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The natural identifier of the location associated to the Equipment Configuration. The natural
    /// identifier of the Equipment Type starting from which the Equipment Configuration has been created.
    /// Maximum length: 255
    /// </summary>
    public string? EquipmentTypeNId { get; set; }
}
