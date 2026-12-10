using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.HNS_MS.Entities;

/// <summary>
/// Defines a Hazard &amp; Safety Pictogram of Configuration with a Sequence property used for ordering
/// purposes.
/// </summary>
[OpcenterApp(OpcenterApps.HazardAndSafety)]
public class HazardAndSafetyPictogramsOfConfiguration : Entity<HazardAndSafetyPictogramsOfConfiguration>
{
    /// <summary>
    /// This value denotes the order in which the Pictograms of Configuration are displayed when the related
    /// Hazard And Safety Configuration is displayed on the user interface.
    /// </summary>
    public int? Sequence { get; set; }

    /// <summary>
    /// Defines an intermediary relationship with HazardAndSafetyPictogram through PictogramsOfConfiguration
    /// thus allowing a HazardAndSafetyConfiguration have multiple HazardAndSafetyPictograms, each with its
    /// own Sequence value.
    /// </summary>
    public HazardAndSafetyConfiguration? Configuration { get; set; }

    /// <summary>
    /// Defines an intermediary relationship with HazardAndSafetyConfiguration through
    /// PictogramsOfConfiguration thus allowing an associated HazardAndSafetyPictogram to multiple
    /// HazardAndSafetyConfigurations have separate Sequence values.
    /// </summary>
    public HazardAndSafetyPictogram? Pictogram { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Configuration.
    /// </summary>
    public Guid? Configuration_Id { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Pictogram.
    /// </summary>
    public Guid? Pictogram_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related HazardAndSafetyConfiguration used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? Configuration_IsDeleted { get; set; }

    /// <summary>
    /// The logical deletion value of the related HazardAndSafetyPictogram used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? Pictogram_IsDeleted { get; set; }
}
