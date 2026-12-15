using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.UDM_RF;

namespace Opcenter.Sdk.Librarys.TSK_MS.Entities;

/// <summary>
/// Defines the User Field related to a Task Context Definition entity.
/// </summary>
[OpcenterApp(OpcenterApps.Task)]
public class TaskContextDefinitionUserField : Entity<TaskContextDefinitionUserField>
{
    /// <summary>
    /// The natural key identifier of the Task Context Definition User Field. Maximum length: 255 Part of the
    /// logical key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The value of the Task Context Definition User Field. Maximum length: 512
    /// </summary>
    public string? UserFieldValue { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public TaskContextDefinition? TaskContextDefinition { get; set; }

    /// <summary>
    /// The type of the Task Context Definition User Field.
    /// </summary>
    public SupportedTypes? UserFieldType { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by TaskContextDefinition.
    /// </summary>
    public Guid? TaskContextDefinition_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related TaskContextDefinition used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? TaskContextDefinition_IsDeleted { get; set; }
}
