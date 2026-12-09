using Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.MasterData.Entitys.Types.PIMaterial_MS.Contracts;

/// <summary>
/// Use this parameter type to define a Material Property with Attributes
/// </summary>
public class MaterialPropertyExtendedType
{
    /// <summary>
    /// Mandatory property to use MaterialPropertyExtendedType parameter type. This property is used to set
    /// all the properties for the material property,
    /// </summary>
    public PropertyParameterTypeCreate? MaterialProperty { get; set; }

    /// <summary>
    /// The category of the Material Property. Maximum length: 512
    /// </summary>
    public string? PropertyCategory { get; set; }

    /// <summary>
    /// Defines the Attributes related to a Material Property.
    /// </summary>
    public List<PropertyAttributeParameterType>? MaterialPropertyAttributes { get; set; }
}
