using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.TSK_MS.Entities;

/// <summary>
/// The definition of a task. This entity will be used to create a task at runtime.
/// </summary>
[OpcenterApp(OpcenterApps.Task)]
public class TaskDefinition : Entity<TaskDefinition>
{
    private List<TaskDefinitionFacet>? _facets;

    /// <summary>
    /// The Opcenter Revision field.
    /// </summary>
    public string? Revision { get; set; }

    /// <summary>
    /// The Opcenter SourceRevision field.
    /// </summary>
    public string? SourceRevision { get; set; }

    /// <summary>
    /// The Opcenter IsCurrent field.
    /// </summary>
    public bool? IsCurrent { get; set; }

    /// <summary>
    /// The name assigned to the Task Definition.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Task Definition.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The custom UI to be used for creating editing or view a specific Task Definition.
    /// </summary>
    public string? TaskDefinitionUI { get; set; }

    /// <summary>
    /// The custom message displayed when an error occurs during the execution of the Task.
    /// </summary>
    public string? TaskMessageUI { get; set; }

    /// <summary>
    /// The natural key identifier of the Task Type.
    /// </summary>
    public string? TaskTypeNId { get; set; }

    /// <summary>
    /// The natural key identifier of the Task Definition. Part of the logical key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The custom UI used for the execution of the Task.
    /// </summary>
    public string? TaskUI { get; set; }

    /// <summary>
    /// The name of the type of the specialized Task Entity in the writing Model. Maximum length: 255
    /// </summary>
    public string? TaskEntityType { get; set; }

    /// <summary>
    /// The custom UI to be used for creating editing or view a specific Task. Maximum length: 255
    /// </summary>
    public string? TaskInstanceUI { get; set; }

    /// <summary>
    /// The icon used to represent a Task in the Operator Task List. Maximum length: 255
    /// </summary>
    public string? TaskTypeIcon { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public List<TaskContextDefinition>? TaskContextDefinitions { get; set; }

    /// <summary>
    /// The Opcenter TaskDefinitionParameters field.
    /// </summary>
    [PublishedIn(OpcenterApps.BPFlow, OpcenterApps.MaterialIssuing, OpcenterApps.OPCTasks, OpcenterApps.PICore, OpcenterApps.SBTask, OpcenterApps.SearchTask, OpcenterApps.SistarTask, OpcenterApps.Task, OpcenterApps.UDM, OpcenterApps.WITask)]
    public List<TaskDefinitionParameter>? TaskDefinitionParameters { get; set; }

    /// <summary>
    /// The facets loaded for this TaskDefinition. Use OfType to select a particular extension.
    /// </summary>
    [JsonIgnore]
    [PublishedIn(OpcenterApps.BPFlow, OpcenterApps.MaterialIssuing, OpcenterApps.PICore, OpcenterApps.SBTask, OpcenterApps.Task, OpcenterApps.UDM)]
    public List<TaskDefinitionFacet>? Facets
    {
        get => _facets;
        set => _facets = Facet<TaskDefinition>.Attach(this, value);
    }
}
