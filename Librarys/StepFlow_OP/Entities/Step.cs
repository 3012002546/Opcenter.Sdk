using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.StepFlow_OP.Entities;

/// <summary>
/// Represents a Step of a Step Flow. A Step is the runtime equivalent of a Step Definition.
/// </summary>
[OpcenterApp(OpcenterApps.StepFlow)]
public class Step : Entity<Step>
{
    /// <summary>
    /// The natural key identifier of the Step. Maximum length: 255
    /// </summary>
    public string? NId { get; set; }

    /// <summary>
    /// The name of the Step.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The description of the Step.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The type of user interface that will be displayed for rendering the Step at runtime. Maximum length:
    /// 255
    /// </summary>
    public string? UIType { get; set; }

    /// <summary>
    /// The reference of user interface that will be displayed for rendering the Step at runtime. Maximum
    /// length: 255
    /// </summary>
    public string? UISource { get; set; }

    /// <summary>
    /// Flag indicating if the Step is the starting one for the related Step Flow. Default: false
    /// </summary>
    public bool? IsInitial { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public StepFlow? StepFlow { get; set; }

    /// <summary>
    /// NId of the Step toward which the Step Flow engine must redirect the user when it cancels the current
    /// Step execution. Maximum length: 255
    /// </summary>
    public string? CancelStepNId { get; set; }

    /// <summary>
    /// The argument containing the query for saerch and select. Maximum length: 255
    /// </summary>
    public string? Argument { get; set; }

    /// <summary>
    /// The Opcenter StepTransitions field.
    /// </summary>
    public List<StepTransition>? StepTransitions { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by StepFlow.
    /// </summary>
    public Guid? StepFlow_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related StepFlow used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? StepFlow_IsDeleted { get; set; }
}
