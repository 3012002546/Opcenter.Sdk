namespace Opcenter.Sdk.MasterData.Entitys.StepFlow_MS;

/// <summary>
/// Represents a Step Flow Definition, composed of Step Definitions and Step Definition Transitions.
/// </summary>
[OpcenterApp(OpcenterApps.StepFlow)]
public class StepFlowDefinition : Entity<StepFlowDefinition>
{
    /// <summary>
    /// The natural key identifier of the Step Flow Definition. Maximum length: 255 Part of the logical key in
    /// the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name of the Step Flow Definition.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The description of the Step Flow Definition.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The type of the Step Flow Definition. Maximum length: 255
    /// </summary>
    public string? Type { get; set; }

    /// <summary>
    /// The Opcenter StepDefinitions field.
    /// </summary>
    public List<StepDefinition>? StepDefinitions { get; set; }
}
