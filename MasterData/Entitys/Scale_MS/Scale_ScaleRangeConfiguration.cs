namespace Opcenter.Sdk.MasterData.Entitys.Scale_MS;

/// <summary>
/// Represents the configuration of a range of a manufacturing scale: used with ScaleConfiguration Entities.
/// </summary>
[OpcenterApp(OpcenterApps.Scale)]
public class Scale_ScaleRangeConfiguration : Entity<Scale_ScaleRangeConfiguration>
{
    /// <summary>
    /// The natural identifier of the related EquipmentConfiguration. Maximum length: 255
    /// </summary>
    public string? EquipmentConfigurationNId { get; set; }

    /// <summary>
    /// The natural identifier of the unit of measure of this ScaleRangeConfiguration. Maximum length: 255
    /// </summary>
    public string? UoMNId { get; set; }

    /// <summary>
    /// The minimum value of this ScaleRangeConfiguration.
    /// </summary>
    public decimal MinValue { get; set; }

    /// <summary>
    /// The maximum value of this ScaleRangeConfiguration.
    /// </summary>
    public decimal MaxValue { get; set; }

    /// <summary>
    /// The precision of this ScaleRangeConfiguration.
    /// </summary>
    public decimal Precision { get; set; }
}
