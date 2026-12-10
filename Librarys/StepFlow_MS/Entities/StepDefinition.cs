using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.StepFlow_MS.Entities;

/// <summary>
/// Represents a Step Definition of a Step Flow Definition.
/// </summary>
[OpcenterApp(OpcenterApps.StepFlow)]
public class StepDefinition : Entity<StepDefinition>
{
    /// <summary>
    /// The natural key identifier of the Step Definition. Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name of the Step Definition.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The description of the Step Definition.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The type of user interface that will be displayed for rendering the Step Definition at runtime.
    /// Maximum length: 255
    /// </summary>
    public string? UIType { get; set; }

    /// <summary>
    /// The reference of user interface that will be displayed for rendering the Step Definition at runtime.
    /// Maximum length: 255
    /// </summary>
    public string? UISource { get; set; }

    /// <summary>
    /// Flag indicating if the Step Definition is the starting one for the related Step Flow Definition.
    /// Default: false
    /// </summary>
    public bool? IsInitial { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public StepFlowDefinition? StepFlowDefinition { get; set; }

    /// <summary>
    /// NId of the Step Definition toward which the user must be redirected when it wants to cancel the
    /// execution of the current Step Definition. Maximum length: 255
    /// </summary>
    public string? CancelStepDefinitionNId { get; set; }

    /// <summary>
    /// - Maximum length: 255 Part of the logical key in the Opcenter model.
    /// </summary>
    public string StepFlowDefinitionNId { get; set; } = string.Empty;

    /// <summary>
    /// The argument containing the query for search and select. Maximum length: 255
    /// </summary>
    public string? Argument { get; set; }

    /// <summary>
    /// The Opcenter StepDefinitionTransitions field.
    /// </summary>
    public List<StepDefinitionTransition>? StepDefinitionTransitions { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by StepFlowDefinition.
    /// </summary>
    public Guid? StepFlowDefinition_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related StepFlowDefinition used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? StepFlowDefinition_IsDeleted { get; set; }
}
