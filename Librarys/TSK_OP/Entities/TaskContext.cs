using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.TSK_OP.Entities;

/// <summary>
/// Defines a base relational context for the Task entity.
/// </summary>
[OpcenterApp(OpcenterApps.Task)]
public class TaskContext : Entity<TaskContext>
{
    /// <summary>
    /// The natural key identifier of the Task Context. Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// FOR INTERNAL USE ONLY.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// FOR INTERNAL USE ONLY.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// FOR INTERNAL USE ONLY Maximum length: 255
    /// </summary>
    public string? ContextEntityType { get; set; }

    /// <summary>
    /// A navigation property to access the related entity. Part of the logical key in the Opcenter model.
    /// </summary>
    public Task? Task { get; set; }

    /// <summary>
    /// The natural key identifier of the Task Context Definition. Maximum length: 255
    /// </summary>
    public string? ContextDefinitionNId { get; set; }

    /// <summary>
    /// The Opcenter UserFields field.
    /// </summary>
    public List<TaskContextUserField>? UserFields { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Task.
    /// </summary>
    public Guid? Task_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related Task used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? Task_IsDeleted { get; set; }
}
