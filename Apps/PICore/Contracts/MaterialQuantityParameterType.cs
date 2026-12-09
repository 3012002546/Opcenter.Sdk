namespace Opcenter.Sdk.Apps.PICore.Contracts;

/// <summary>
/// Use this parameter type to retrieve information on the quantity of a specific material.
/// </summary>
public class MaterialQuantityParameterType
{
    /// <summary>
    /// The natural identifier of the Material. Maximum length: 255
    /// </summary>
    public string MaterialNId { get; set; } = string.Empty;

    /// <summary>
    /// The revision of the material. An empty field implies the use of the current revion of the material.
    /// Maximum length: 255
    /// </summary>
    public string? MaterialRevision { get; set; }

    /// <summary>
    /// The quantity of the material, in terms of value and unit of measure.
    /// </summary>
    public global::Opcenter.Sdk.Librarys.UDM_RF.Contracts.QuantityParameterType? MaterialQuantity { get; set; }
}
