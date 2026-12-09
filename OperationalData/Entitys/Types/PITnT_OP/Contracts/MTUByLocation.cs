namespace Opcenter.Sdk.OperationalData.Entitys.Types.PITnT_OP.Contracts;

/// <summary>
/// Represents the MTUByLocation value used by Opcenter.
/// </summary>
public class MTUByLocation
{
    /// <summary>
    /// The Opcenter MTUNId input field. Maximum length: 255.
    /// </summary>
    public string MTUNId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter EquipmentNId input field. Maximum length: 255.
    /// </summary>
    public string? EquipmentNId { get; set; }

    /// <summary>
    /// The Opcenter FromTime input field.
    /// </summary>
    public DateTimeOffset FromTime { get; set; }

    /// <summary>
    /// The Opcenter ToTime input field.
    /// </summary>
    public DateTimeOffset? ToTime { get; set; }

    /// <summary>
    /// The Opcenter TimeInterval input field.
    /// </summary>
    public TimeSpan? TimeInterval { get; set; }
}
