using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.MasterData.Entitys.Types.EQU_MS.Contracts;

/// <summary>
/// Defines the parameter type of a custom Property containing a list of attributes.
/// </summary>
public class PropertyWithAttributesParameterType
{
    /// <summary>
    /// The natural identifier of the Property. Maximum length: 255
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The type of the Property.
    /// </summary>
    public SupportedTypes PropertyType { get; set; }

    /// <summary>
    /// The value of the Property. Maximum length: 255
    /// </summary>
    public string? PropertyValue { get; set; }

    /// <summary>
    /// The list of Attributes that can be added to the Property.
    /// </summary>
    public List<PropertyParameterType>? Attributes { get; set; }

    /// <summary>
    /// IIf true the property value can be modified at runtime.
    /// </summary>
    public bool? Operational { get; set; }
}
