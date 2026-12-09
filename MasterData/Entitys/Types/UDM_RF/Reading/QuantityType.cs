namespace Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Reading;

/// <summary>
/// Represents the QuantityType value used by Opcenter.
/// </summary>
public class QuantityType
{
    /// <summary>
    /// The Opcenter UoMNId input field.
    /// </summary>
    public string? UoMNId { get; set; }

    /// <summary>
    /// The Opcenter QuantityValue input field.
    /// </summary>
    public decimal? QuantityValue { get; set; }
}
