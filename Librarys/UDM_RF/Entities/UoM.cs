using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.UDM_RF.Entities;

/// <summary>
/// Defines a Unit of Measure, that is the standard for measuring a physical quantity, belonging
/// to a specific physical category (the Unit of Measure Dimension).
/// </summary>
[OpcenterApp(OpcenterApps.Reference)]
public class UoM : Entity<UoM>
{
    /// <summary>
    /// The natural key identifier of the Unit of Measure.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// Part of the logical key in the Opcenter model.
    /// </remarks>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// Flag that defines the visibility of the entity. If set to true, the entity is not
    /// displayed within the configuration environment.
    /// </summary>
    /// <remarks>
    /// The Opcenter default is false.
    /// </remarks>
    public bool? IsHidden { get; set; }

    /// <summary>
    /// Flag indicating if the Unit of Measure has been created by the system. If set to true,
    /// the Unit of Measure cannot be deleted.
    /// </summary>
    /// <remarks>
    /// The Opcenter default is false.
    /// </remarks>
    public bool? IsSystemDefined { get; set; }

    /// <summary>
    /// The name assigned to the Unit of Measure.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Unit of Measure.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by UoMDimension.
    /// </summary>
    public Guid? UoMDimension_Id { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by UoMBase.
    /// </summary>
    public Guid? UoMBase_Id { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public UoMDimension? UoMDimension { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public UoM? UoMBase { get; set; }

    /// <summary>
    /// The logical deletion value of the related UoMDimension used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? UoMDimension_IsDeleted { get; set; }

    /// <summary>
    /// The logical deletion value of the related UoM used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? UoMBase_IsDeleted { get; set; }
}
