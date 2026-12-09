using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts;

/// <summary>
/// Represents the PropertyParameterTypeUpdate value used by Opcenter.
/// </summary>
public class PropertyParameterTypeUpdate
{
    /// <summary>
    /// The Opcenter PropertyNId input field. Maximum length: 255.
    /// </summary>
    public string PropertyNId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter PropertyType input field.
    /// </summary>
    public SupportedTypes? PropertyType { get; set; }

    /// <summary>
    /// The Opcenter PropertyUoMNId input field. Maximum length: 255.
    /// </summary>
    public string? PropertyUoMNId { get; set; }

    /// <summary>
    /// The Opcenter PropertyValue input field. Maximum length: 512.
    /// </summary>
    public string? PropertyValue { get; set; }
}
