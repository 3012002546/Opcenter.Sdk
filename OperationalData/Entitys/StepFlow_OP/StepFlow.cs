namespace Opcenter.Sdk.OperationalData.Entitys.StepFlow_OP;

/// <summary>
/// Represents a Step Flow, composed of Steps and Step Transitions. A Step Flow is the runtime equivalent of a
/// Step Flow Definition.
/// </summary>
[OpcenterApp(OpcenterApps.StepFlow)]
public class StepFlow : Entity<StepFlow>
{
    /// <summary>
    /// The natural key identifier of the Step Flow. Maximum length: 255
    /// </summary>
    public string? NId { get; set; }

    /// <summary>
    /// The name of the Step Flow.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The description of the Step Flow.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The type of the Step Flow. Maximum length: 255
    /// </summary>
    public string? Type { get; set; }

    /// <summary>
    /// The Opcenter Steps field.
    /// </summary>
    public List<Step>? Steps { get; set; }
}
