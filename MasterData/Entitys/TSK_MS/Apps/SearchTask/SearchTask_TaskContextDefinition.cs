namespace Opcenter.Sdk.MasterData.Entitys.TSK_MS.Apps.SearchTask;

/// <summary>
/// Defines a base relational context for the Task Definition entity.
/// </summary>
[OpcenterApp(OpcenterApps.SearchTask)]
public class SearchTask_TaskContextDefinition : Entity<SearchTask_TaskContextDefinition>
{
    /// <summary>
    /// The natural key identifier of the Task Context Definition. Maximum length: 255 Part of the logical key
    /// in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Task Context Definition.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Task Context Definition.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The name of the type of the specialized Task Context Definition in the writing Model. Maximum length:
    /// 255
    /// </summary>
    public string? ContextEntityType { get; set; }

    /// <summary>
    /// The Opcenter UserFields field.
    /// </summary>
    public List<SearchTask_TaskContextDefinitionUserField>? UserFields { get; set; }

    /// <summary>
    /// The Opcenter TaskDefinitions field.
    /// </summary>
    public List<SearchTask_TaskDefinition>? TaskDefinitions { get; set; }
}
