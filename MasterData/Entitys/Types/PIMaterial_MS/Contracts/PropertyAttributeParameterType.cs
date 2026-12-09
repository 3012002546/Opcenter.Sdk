using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.MasterData.Entitys.Types.PIMaterial_MS.Contracts;

/// <summary>
/// Use this parameter type to define a Material Property Attribute
/// </summary>
public class PropertyAttributeParameterType
{
    /// <summary>
    /// The natural identifier of the Material Property Attribute Maximum length: 255
    /// </summary>
    public string AttributeNId { get; set; } = string.Empty;

    /// <summary>
    /// The Type of the Material Property Attribute
    /// </summary>
    public SupportedTypes AttributeType { get; set; }

    /// <summary>
    /// The value of the Material Property Attribute Maximum length: 512
    /// </summary>
    public string? AttributeValue { get; set; }
}
