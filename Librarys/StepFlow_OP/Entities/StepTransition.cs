using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.StepFlow_OP.Entities;

/// <summary>
/// Represents a Step Transition between two Steps of a Step Flow. A Step Transition is the runtime equivalent
/// of a Step Transition Definition.
/// </summary>
[OpcenterApp(OpcenterApps.StepFlow)]
public class StepTransition : Entity<StepTransition>
{
    /// <summary>
    /// The natural key identifier of the Step Transition. Maximum length: 255
    /// </summary>
    public string? NId { get; set; }

    /// <summary>
    /// The name of the Step Transition.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The description of the Step Transition.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The natural key identifier of the Step that the Step Transition will lead to after being executed.
    /// Maximum length: 255
    /// </summary>
    public string? DestinationStepNId { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public Step? Step { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Step.
    /// </summary>
    public Guid? Step_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related Step used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? Step_IsDeleted { get; set; }
}
