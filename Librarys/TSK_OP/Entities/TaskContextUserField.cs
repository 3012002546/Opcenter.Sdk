using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.UDM_RF;

namespace Opcenter.Sdk.Librarys.TSK_OP.Entities;

/// <summary>
/// Defines the User Field related to a Task Context entity.
/// </summary>
[OpcenterApp(OpcenterApps.Task)]
public class TaskContextUserField : Entity<TaskContextUserField>
{
    /// <summary>
    /// The natural key identifier of the Task Context User Field. Maximum length: 255 Part of the logical key
    /// in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The value of the Task Context User Field. Maximum length: 512
    /// </summary>
    public string? UserFieldValue { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public TaskContext? TaskContext { get; set; }

    /// <summary>
    /// The type of the Task Context User Field.
    /// </summary>
    public SupportedTypes? UserFieldType { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by TaskContext.
    /// </summary>
    public Guid? TaskContext_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related TaskContext used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? TaskContext_IsDeleted { get; set; }
}
