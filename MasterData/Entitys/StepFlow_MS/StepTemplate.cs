namespace Opcenter.Sdk.MasterData.Entitys.StepFlow_MS;

/// <summary>
/// Represents a template for the creation of a Step in a Step Flow.
/// </summary>
[OpcenterApp(OpcenterApps.StepFlow)]
public class StepTemplate : Entity<StepTemplate>
{
    /// <summary>
    /// The natural key identifier of the Step Template. Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name of the Step Template.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The description of the Step Template.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The type of user interface that will be displayed for rendering the Step Template at runtime. Maximum
    /// length: 255
    /// </summary>
    public string? UIType { get; set; }

    /// <summary>
    /// The reference to the user interface that will be displayed for rendering the Step Template at runtime.
    /// Maximum length: 255
    /// </summary>
    public string? UISource { get; set; }

    /// <summary>
    /// The Argument used for Search and Select. Maximum length: 255
    /// </summary>
    public string? Argument { get; set; }

    /// <summary>
    /// The Opcenter Transitions field.
    /// </summary>
    public List<StepTemplateTransition>? Transitions { get; set; }
}
