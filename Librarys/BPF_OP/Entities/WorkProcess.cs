using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.UDM_RF.Reading;

namespace Opcenter.Sdk.Librarys.BPF_OP.Entities;

/// <summary>
/// A runtime Work Process instance.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public class WorkProcess : Entity<WorkProcess>
{
    /// <summary>
    /// The natural key identifier of the Process Definition. Maximum length: 255
    /// </summary>
    public string? ProcessDefinitionNId { get; set; }

    /// <summary>
    /// The revision of the Process Definition. Maximum length: 255
    /// </summary>
    public string? ProcessDefinitionRevision { get; set; }

    /// <summary>
    /// The name assigned to the Work Process.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Work Process.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The natural key identifier of the Work Process. Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The status of the Work Process.
    /// </summary>
    public StatusType? Status { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public WorkProcess? ParentWorkProcess { get; set; }

    /// <summary>
    /// The last modification timestamp of the Process Definition.
    /// </summary>
    public DateTimeOffset? ProcessDefinitionTimestamp { get; set; }

    /// <summary>
    /// The level of recursive calling. The 50 levels are supported Default: 0
    /// </summary>
    public int? Depth { get; set; }

    /// <summary>
    /// The Opcenter Variables field.
    /// </summary>
    [PublishedIn(OpcenterApps.BPFlow)]
    public List<WorkProcessVariable>? Variables { get; set; }

    /// <summary>
    /// The Opcenter Contexts field.
    /// </summary>
    [PublishedIn(OpcenterApps.BPFlow, OpcenterApps.PICore)]
    public List<WorkProcessContext>? Contexts { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by ParentWorkProcess.
    /// </summary>
    public Guid? ParentWorkProcess_Id { get; set; }

    /// <summary>
    /// The Opcenter WorkProcesses field.
    /// </summary>
    public List<WorkProcess>? WorkProcesses { get; set; }

    /// <summary>
    /// The logical deletion value of the related WorkProcess used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? ParentWorkProcess_IsDeleted { get; set; }
}
