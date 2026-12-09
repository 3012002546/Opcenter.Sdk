using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.MasterData.Entitys.Types.EQU_MS.Contracts;

/// <summary>
/// Defines the parameter type of a custom Property.
/// </summary>
public class PropertyParameterType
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
    /// The value of the Property. Maximum length: 512
    /// </summary>
    public string? PropertyValue { get; set; }

    /// <summary>
    /// IIf true the property value can be modified at runtime.
    /// </summary>
    public bool? Operational { get; set; }
}
