using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.DEF_MS.Entities;

/// <summary>
/// Represents Child Failures List
/// </summary>
[OpcenterApp(OpcenterApps.Defect)]
public class FailureChild : Entity<FailureChild>
{
    /// <summary>
    /// -
    /// </summary>
    public Failure? FailureParent { get; set; }

    /// <summary>
    /// The primary key identifier of the ChildFailure Maximum length: 255
    /// </summary>
    public string? FailureChildNId { get; set; }

    /// <summary>
    /// Revision of the ChildFailure
    /// </summary>
    public string? FailureChildRevision { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by FailureParent.
    /// </summary>
    public Guid? FailureParent_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related Failure used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? FailureParent_IsDeleted { get; set; }
}
