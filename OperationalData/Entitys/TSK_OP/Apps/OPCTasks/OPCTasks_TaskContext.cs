namespace Opcenter.Sdk.OperationalData.Entitys.TSK_OP.Apps.OPCTasks;

/// <summary>
/// Defines a base relational context for the Task entity.
/// </summary>
[OpcenterApp(OpcenterApps.OPCTasks)]
public class OPCTasks_TaskContext : Entity<OPCTasks_TaskContext>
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
    public OPCTasks_Task? Task { get; set; }

    /// <summary>
    /// The natural key identifier of the Task Context Definition. Maximum length: 255
    /// </summary>
    public string? ContextDefinitionNId { get; set; }

    /// <summary>
    /// The Opcenter UserFields field.
    /// </summary>
    public List<OPCTasks_TaskContextUserField>? UserFields { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Task.
    /// </summary>
    public Guid? Task_Id { get; set; }
}
