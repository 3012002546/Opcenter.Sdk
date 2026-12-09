namespace Opcenter.Sdk.MasterData.Entitys.Types.StepFlow.Contracts;

/// <summary>
/// Use this parameter type to define a Step.
/// </summary>
public class StepParameterType
{
    /// <summary>
    /// The natural key identifier of the Step. Maximum length: 255
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name of the Step. Maximum length: 255
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The description of the Step. Maximum length: 255
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The type of user interface that will be displayed for rendering the Step at runtime. Maximum length:
    /// 255
    /// </summary>
    public string UIType { get; set; } = string.Empty;

    /// <summary>
    /// The reference of user interface that will be displayed for rendering the Step at runtime. Maximum
    /// length: 255
    /// </summary>
    public string UISource { get; set; } = string.Empty;

    /// <summary>
    /// Flag indicating if the Step is the starting one for the related Step Flow.
    /// </summary>
    public bool? IsInitial { get; set; }

    /// <summary>
    /// List of StepTransitions
    /// </summary>
    public List<StepTransitionParameterType>? StepTransitions { get; set; }

    /// <summary>
    /// NId of the Step toward which the Step Flow engine must redirect the user when it cancels the current
    /// Step execution. Maximum length: 255
    /// </summary>
    public string? CancelStepNId { get; set; }

    /// <summary>
    /// The unique key identifier of the Step.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// The natural key identifier of the related Step Flow. Maximum length: 255
    /// </summary>
    public string StepFlowNId { get; set; } = string.Empty;

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? Argument { get; set; }
}
