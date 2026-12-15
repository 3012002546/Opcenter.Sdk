using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.UDM_RF;

namespace Opcenter.Sdk.Librarys.MAT_OP.Entities;

/// <summary>
/// Defines a Material Lot Property.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public class MaterialLotProperty : Entity<MaterialLotProperty>
{
    /// <summary>
    /// The natural key identifier of the Material Lot Property. Maximum length: 255 Part of the logical key
    /// in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The value of the Material Lot Property. Maximum length: 512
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
    public MaterialLot? MaterialLot { get; set; }

    /// <summary>
    /// The type of the Material Lot Property.
    /// </summary>
    public SupportedTypes? PropertyType { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by MaterialLot.
    /// </summary>
    public Guid? MaterialLot_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related MaterialLot used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? MaterialLot_IsDeleted { get; set; }
}
