namespace Opcenter.Sdk.OperationalData.Entitys.Types.Task.Contracts;

/// <summary>
/// Set of parameters containing information regarding a Status in terms of the related State Machine and the
/// Status identifiers.
/// </summary>
public class StateMachineStatusNIdParameterType
{
    /// <summary>
    /// Natural Identifier of the State Machine. Maximum length: 255
    /// </summary>
    public string StateMachineNId { get; set; } = string.Empty;

    /// <summary>
    /// Natural Identifier of the Status. Maximum length: 255
    /// </summary>
    public string StatusNId { get; set; } = string.Empty;
}
