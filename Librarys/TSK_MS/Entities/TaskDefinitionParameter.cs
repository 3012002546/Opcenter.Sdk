using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.UDM_RF;

namespace Opcenter.Sdk.Librarys.TSK_MS.Entities;

/// <summary>
/// The definition properties of a task. These properties will be used to fill the properties of a task at
/// runtime.
/// </summary>
[OpcenterApp(OpcenterApps.Task)]
public class TaskDefinitionParameter : Entity<TaskDefinitionParameter>
{
    private List<TaskDefinitionParameterFacet>? _facets;

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public TaskDefinition? TaskDefinition { get; set; }

    /// <summary>
    /// The natural key identifier of the parameter. Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The value of the parameter. Maximum length: 512
    /// </summary>
    public string? ParameterValue { get; set; }

    /// <summary>
    /// The UoM of the parameter when it represents a quantity. Maximum length: 255
    /// </summary>
    public string? ParameterUoMNId { get; set; }

    /// <summary>
    /// Indicates if the parameter is one of the following: 0 = input/output, 1 = input, 2 = output Default:
    /// Input_Output
    /// </summary>
    public global::Opcenter.Sdk.Librarys.TSK_MS.Reading.TaskDefinitionParameterDirections? Direction { get; set; }

    /// <summary>
    /// Indicates if at runtime the value of the parameter can be modified or not. Default: false
    /// </summary>
    public bool? IsReadOnly { get; set; }

    /// <summary>
    /// The type of the parameter.
    /// </summary>
    public SupportedTypes? ParameterType { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by TaskDefinition.
    /// </summary>
    public Guid? TaskDefinition_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related TaskDefinition used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? TaskDefinition_IsDeleted { get; set; }

    /// <summary>
    /// The facets loaded for this TaskDefinitionParameter. Use OfType to select a particular extension.
    /// </summary>
    [JsonIgnore]
    [PublishedIn(OpcenterApps.BPFlow, OpcenterApps.MaterialIssuing, OpcenterApps.PICore, OpcenterApps.SBTask, OpcenterApps.Task, OpcenterApps.UDM)]
    public List<TaskDefinitionParameterFacet>? Facets
    {
        get => _facets;
        set => _facets = Facet<TaskDefinitionParameter>.Attach(this, value);
    }
}
