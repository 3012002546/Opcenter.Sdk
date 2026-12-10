using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.StepFlow_MS.Entities;

/// <summary>
/// Represents a Step Definition Transition between two Step Definitions of a Step Flow Definition. A Step
/// Definition Transition has a parent Step Definition and redirects to a destination Step Definition.
/// </summary>
[OpcenterApp(OpcenterApps.StepFlow)]
public class StepDefinitionTransition : Entity<StepDefinitionTransition>
{
    /// <summary>
    /// The natural key identifier of the Step Definition Transition. Maximum length: 255 Part of the logical
    /// key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name of the Step Definition Transition.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The description of the Step Definition Transition.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The natural key identifier of the Step Definition that the Step Definition Transition will lead to
    /// after being executed. Maximum length: 255
    /// </summary>
    public string? DestinationStepDefinitionNId { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public StepDefinition? StepDefinition { get; set; }

    /// <summary>
    /// - Maximum length: 255 Part of the logical key in the Opcenter model.
    /// </summary>
    public string StepFlowDefinitionNId { get; set; } = string.Empty;

    /// <summary>
    /// - Maximum length: 255 Part of the logical key in the Opcenter model.
    /// </summary>
    public string StepDefinitionNId { get; set; } = string.Empty;

    /// <summary>
    /// Identifier of the entity referenced by StepDefinition.
    /// </summary>
    public Guid? StepDefinition_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related StepDefinition used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? StepDefinition_IsDeleted { get; set; }
}
