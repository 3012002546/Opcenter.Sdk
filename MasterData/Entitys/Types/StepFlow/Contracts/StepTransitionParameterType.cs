namespace Opcenter.Sdk.MasterData.Entitys.Types.StepFlow.Contracts;

/// <summary>
/// Use this parameter type to define a StepTransition
/// </summary>
public class StepTransitionParameterType
{
    /// <summary>
    /// The natural key identifier of the Step Transition. Maximum length: 255
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name of the Step Transition. Maximum length: 255
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The description of the Step Transition. Maximum length: 255
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The natural key identifier of the Step that the Step Transition will lead to after being executed.
    /// Maximum length: 255
    /// </summary>
    public string? DestinationStepNId { get; set; }
}
