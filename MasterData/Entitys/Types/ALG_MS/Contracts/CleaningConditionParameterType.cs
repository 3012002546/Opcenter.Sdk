namespace Opcenter.Sdk.MasterData.Entitys.Types.ALG_MS.Contracts;

/// <summary>
/// Parameter type to represent the Cleaning Condition of a Rule for update rule command.
/// </summary>
public class CleaningConditionParameterType
{
    /// <summary>
    /// The natural key identifier of the Rule. Maximum length: 255
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Cleaning Condition. Maximum length: 255
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the cleaning condition. Maximum length: 512
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The expression denoting the condition formed from filter clauses. Maximum length: 1024
    /// </summary>
    public string? Expression { get; set; }
}
