using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.StepFlow_MS.Entities;

/// <summary>
/// Represents a template for the creation of a Step Transition.
/// </summary>
[OpcenterApp(OpcenterApps.StepFlow)]
public class StepTemplateTransition : Entity<StepTemplateTransition>
{
    /// <summary>
    /// The natural key identifier of the Step Template Transition. Maximum length: 255 Part of the logical
    /// key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name of the Step Template Transition.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The description of the Step Template Transition.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public StepTemplate? ParentStep { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by ParentStep.
    /// </summary>
    public Guid? ParentStep_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related StepTemplate used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? ParentStep_IsDeleted { get; set; }
}
