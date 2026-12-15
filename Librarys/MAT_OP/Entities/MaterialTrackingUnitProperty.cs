using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.UDM_RF;

namespace Opcenter.Sdk.Librarys.MAT_OP.Entities;

/// <summary>
/// Defines a Material Tracking Unit Property.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public class MaterialTrackingUnitProperty : Entity<MaterialTrackingUnitProperty>
{
    /// <summary>
    /// The natural key identifier of the Material TrackingUnit Property. Maximum length: 255 Part of the
    /// logical key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The value of the Material TrackingUnit Property. Maximum length: 512
    /// </summary>
    public string? PropertyValue { get; set; }

    /// <summary>
    /// The natural key identifier of the Unit of Measure of the property when it represents a quantity.
    /// Maximum length: 255
    /// </summary>
    public string? PropertyUoMNId { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public MaterialTrackingUnit? MaterialTrackingUnit { get; set; }

    /// <summary>
    /// The type of the Material TrackingUnit Property.
    /// </summary>
    public SupportedTypes? PropertyType { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by MaterialTrackingUnit.
    /// </summary>
    public Guid? MaterialTrackingUnit_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related MaterialTrackingUnit used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? MaterialTrackingUnit_IsDeleted { get; set; }
}
