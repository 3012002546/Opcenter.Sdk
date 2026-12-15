using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.UDM_RF;

namespace Opcenter.Sdk.Librarys.TSK_OP.Entities;

/// <summary>
/// Defines the properties of a task.
/// </summary>
[OpcenterApp(OpcenterApps.Task)]
public class TaskParameter : Entity<TaskParameter>
{
    private List<TaskParameterFacet>? _facets;

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public Task? Task { get; set; }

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
    /// Defines if at runtime the value of the parameter can be modified or not. Default: false
    /// </summary>
    public bool? IsReadOnly { get; set; }

    /// <summary>
    /// Indicates if the parameter is one of the following: 0 = input/output, 1 = input, 2 = output Default:
    /// Input_Output
    /// </summary>
    public global::Opcenter.Sdk.Librarys.TSK_MS.Reading.TaskDefinitionParameterDirections? Direction { get; set; }

    /// <summary>
    /// The type of the parameter.
    /// </summary>
    public SupportedTypes? ParameterType { get; set; }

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

    /// <summary>
    /// The facets loaded for this TaskParameter. Use OfType to select a particular extension.
    /// </summary>
    [JsonIgnore]
    [PublishedIn(OpcenterApps.PICore, OpcenterApps.SBTask, OpcenterApps.Task, OpcenterApps.UDM)]
    public List<TaskParameterFacet>? Facets
    {
        get => _facets;
        set => _facets = Facet<TaskParameter>.Attach(this, value);
    }
}
