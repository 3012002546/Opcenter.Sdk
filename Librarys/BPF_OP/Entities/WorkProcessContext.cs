using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.BPF_OP.Entities;

/// <summary>
/// A base context for a Work Process.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public class WorkProcessContext : Entity<WorkProcessContext>
{
    /// <summary>
    /// A navigation property to access the related entity. Part of the logical key in the Opcenter model.
    /// </summary>
    public WorkProcess? WorkProcess { get; set; }

    /// <summary>
    /// The natural key identifier of the Work Process Context. Maximum length: 255 Part of the logical key in
    /// the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The natural key identifier of the Work Process Context Definition. Maximum length: 255
    /// </summary>
    public string? ContextDefinitionNId { get; set; }

    /// <summary>
    /// The Opcenter UserFields field.
    /// </summary>
    public List<WorkProcessContextUserField>? UserFields { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by WorkProcess.
    /// </summary>
    public Guid? WorkProcess_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related WorkProcess used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? WorkProcess_IsDeleted { get; set; }
}
