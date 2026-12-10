using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.BPF_OP.Entities;

/// <summary>
/// FOR INTERNAL USE ONLY. A private Work Process Link between Flow Elements.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public class WorkProcessLink : Entity<WorkProcessLink>
{
    /// <summary>
    /// The loginal condition that has to be satisfied to traverse the link. Maximum length: 255
    /// </summary>
    public string? Condition { get; set; }

    /// <summary>
    /// The natural key identifier of the Work Process Link. Maximum length: 255
    /// </summary>
    public string? NId { get; set; }

    /// <summary>
    /// A navigation property to access the related entity. Part of the logical key in the Opcenter model.
    /// </summary>
    public WorkProcessElement? FromElement { get; set; }

    /// <summary>
    /// A navigation property to access the related entity. Part of the logical key in the Opcenter model.
    /// </summary>
    public WorkProcessElement? ToElement { get; set; }

    /// <summary>
    /// Ascending priority for traversing link.
    /// </summary>
    public int? Priority { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by FromElement.
    /// </summary>
    public Guid? FromElement_Id { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by ToElement.
    /// </summary>
    public Guid? ToElement_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related WorkProcessElement used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? FromElement_IsDeleted { get; set; }

    /// <summary>
    /// The logical deletion value of the related WorkProcessElement used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? ToElement_IsDeleted { get; set; }
}
