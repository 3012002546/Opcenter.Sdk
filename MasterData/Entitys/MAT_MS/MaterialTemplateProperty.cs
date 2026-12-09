using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.MasterData.Entitys.MAT_MS;

/// <summary>
/// Defines the Property related to a Material Template.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public class MaterialTemplateProperty : Entity<MaterialTemplateProperty>
{
    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public MaterialTemplate? MaterialTemplate { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by MaterialTemplate.
    /// </summary>
    public Guid? MaterialTemplate_Id { get; set; }

    /// <summary>
    /// The natural key identifier of the Material Template Property.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// Part of the logical key in the Opcenter model.
    /// </remarks>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The value of the Material Template Property.
    /// </summary>
    /// <remarks>
    /// Maximum length is 512.
    /// </remarks>
    public string? PropertyValue { get; set; }

    /// <summary>
    /// The type of the Material Template Property.
    /// </summary>
    public SupportedTypes PropertyType { get; set; }

    /// <summary>
    /// The natural key identifier of the Unit of Measure of the property when it represents a quantity.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// </remarks>
    public string? PropertyUoMNId { get; set; }
}
