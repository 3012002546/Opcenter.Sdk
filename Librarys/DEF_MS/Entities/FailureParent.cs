using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.DEF_MS.Entities;

/// <summary>
/// Represents Parent Failures List
/// </summary>
[OpcenterApp(OpcenterApps.Defect)]
public class FailureParent : Entity<FailureParent>
{
    /// <summary>
    /// -
    /// </summary>
    public Failure? FailureChild { get; set; }

    /// <summary>
    /// The primary key identifier of the ParentFailure Maximum length: 255
    /// </summary>
    public string? FailureParentNId { get; set; }

    /// <summary>
    /// Revision of the ParentFailure
    /// </summary>
    public string? FailureParentRevision { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by FailureChild.
    /// </summary>
    public Guid? FailureChild_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related Failure used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? FailureChild_IsDeleted { get; set; }
}
