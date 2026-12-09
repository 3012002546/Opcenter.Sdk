namespace Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts;

/// <summary>
/// Represents the QuantityParameterType value used by Opcenter.
/// </summary>
public class QuantityParameterType
{
    /// <summary>
    /// The Opcenter UoMNId input field. Maximum length: 255.
    /// </summary>
    public string? UoMNId { get; set; }

    /// <summary>
    /// The Opcenter QuantityValue input field.
    /// </summary>
    public decimal? QuantityValue { get; set; }
}
