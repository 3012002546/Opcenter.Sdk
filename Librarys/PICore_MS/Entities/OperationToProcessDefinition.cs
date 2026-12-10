using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.PICore_MS.Entities;

/// <summary>
/// Represents the link between an Operation and one or more Process Definitions.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class OperationToProcessDefinition : Entity<OperationToProcessDefinition>
{
    /// <summary>
    /// The Operation to which the Process Definition is linked.
    /// </summary>
    public global::Opcenter.Sdk.Librarys.UDM_MS.Entities.Operation? Operation { get; set; }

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
    /// The natural key identifier of the OperationToProcessDefinition. Maximum length: 255 Part of the
    /// logical key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// Identifier of the entity referenced by Operation.
    /// </summary>
    public Guid? Operation_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related Operation used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? Operation_IsDeleted { get; set; }
}
