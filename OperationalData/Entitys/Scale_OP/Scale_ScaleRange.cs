namespace Opcenter.Sdk.OperationalData.Entitys.Scale_OP;

/// <summary>
/// Represents the configuration of a range of a manufacturing scale: used with Scale Entities.
/// </summary>
[OpcenterApp(OpcenterApps.Scale)]
public class Scale_ScaleRange : Entity<Scale_ScaleRange>
{
    /// <summary>
    /// The natural identifier of the related Equipment. Maximum length: 255
    /// </summary>
    public string? EquipmentNId { get; set; }

    /// <summary>
    /// The natural identifier of the unit of measure of this ScaleRange. Maximum length: 255
    /// </summary>
    public string? UoMNId { get; set; }

    /// <summary>
    /// The primary key identifier of the ScaleRangeConfiguration Entity.
    /// </summary>
    public Guid? ScaleRangeConfigurationId { get; set; }

    /// <summary>
    /// The minimum value of this ScaleRange.
    /// </summary>
    public decimal MinValue { get; set; }

    /// <summary>
    /// The maximum value of this ScaleRange.
    /// </summary>
    public decimal MaxValue { get; set; }

    /// <summary>
    /// The precision of this ScaleRange.
    /// </summary>
    public decimal Precision { get; set; }
}
