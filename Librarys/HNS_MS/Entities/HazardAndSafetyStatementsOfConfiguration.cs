using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.HNS_MS.Entities;

/// <summary>
/// Defines a Hazard &amp; Safety Statement of Configuration with a Sequence property used for ordering
/// purposes.
/// </summary>
[OpcenterApp(OpcenterApps.HazardAndSafety)]
public class HazardAndSafetyStatementsOfConfiguration : Entity<HazardAndSafetyStatementsOfConfiguration>
{
    /// <summary>
    /// This value denotes the order in which the Statements of Configuration are displayed when the related
    /// Hazard And Safety Configuration is displayed on the user interface.
    /// </summary>
    public int? Sequence { get; set; }

    /// <summary>
    /// Defines an intermediary relationship with HazardAndSafetyStatement through StatementsOfConfiguration
    /// thus allowing a HazardAndSafetyConfiguration have multiple HazardAndSafetyStatements, each with its
    /// own Sequence value.
    /// </summary>
    public HazardAndSafetyConfiguration? Configuration { get; set; }

    /// <summary>
    /// Defines an intermediary relationship with HazardAndSafetyConfiguration through
    /// StatementsOfConfiguration thus allowing an associated HazardAndSafetyStatement to multiple
    /// HazardAndSafetyConfigurations have separate Sequence values.
    /// </summary>
    public HazardAndSafetyStatement? Statement { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Configuration.
    /// </summary>
    public Guid? Configuration_Id { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Statement.
    /// </summary>
    public Guid? Statement_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related HazardAndSafetyConfiguration used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? Configuration_IsDeleted { get; set; }

    /// <summary>
    /// The logical deletion value of the related HazardAndSafetyStatement used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? Statement_IsDeleted { get; set; }
}
