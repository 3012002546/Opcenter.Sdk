using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.PICore_MS.Entities;

/// <summary>
/// Represents the link between a Work Master Operation and one or more Process Definitions.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class WorkMasterOperationToProcessDefinition : Entity<WorkMasterOperationToProcessDefinition>
{
    /// <summary>
    /// The natural key identifier of the WorkMasterOperationToProcessDefinition entity. Maximum length: 255
    /// Part of the logical key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The natural identifier of the Process Definition. Maximum length: 255
    /// </summary>
    public string? ProcessDefinitionNId { get; set; }

    /// <summary>
    /// The revision of the Process Definition. If this field is empty, the current revision of the Process
    /// Definition is used.
    /// </summary>
    public string? ProcessDefinitionRevision { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public WorkMasterOperation? WorkMasterOperation { get; set; }

    /// <summary>
    /// Specifies whether the ProcessDefinition should be treated as manual and not executed automatically
    /// Default: false
    /// </summary>
    public bool? IsForManualExecution { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by WorkMasterOperation.
    /// </summary>
    public Guid? WorkMasterOperation_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related WorkMasterOperation used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? WorkMasterOperation_IsDeleted { get; set; }
}
