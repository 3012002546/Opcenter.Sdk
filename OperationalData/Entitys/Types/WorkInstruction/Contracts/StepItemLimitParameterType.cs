namespace Opcenter.Sdk.OperationalData.Entitys.Types.WorkInstruction.Contracts;

/// <summary>
/// Get details of step item limits for each step Item
/// </summary>
public class StepItemLimitParameterType
{
    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? ItemNId { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? Target { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? TargetBinding { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? LowLimit { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? LowLimitBinding { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? HighLimit { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? HighLimitBinding { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public Guid WorkInstructionStepItem_Id { get; set; }

    /// <summary>
    /// The Alert maximum Limit of the Work Instruction Step Item. Maximum length: 255
    /// </summary>
    public string? AlertMax { get; set; }

    /// <summary>
    /// The Alert minimum Limit of the Work Instruction Step Item. Maximum length: 255
    /// </summary>
    public string? AlertMin { get; set; }

    /// <summary>
    /// The Caution maximum Limit of the Work Instruction Step Item. Maximum length: 255
    /// </summary>
    public string? CautionMax { get; set; }

    /// <summary>
    /// The Caution minimum Limit of the Work Instruction Step Item. Maximum length: 255
    /// </summary>
    public string? CautionMin { get; set; }

    /// <summary>
    /// Denotes the parameter bound to provide the value for the Alert maximum limit. Maximum length: 255
    /// </summary>
    public string? AlertMaxBinding { get; set; }

    /// <summary>
    /// Denotes the parameter bound to provide the value for the Alert minimum limit. Maximum length: 255
    /// </summary>
    public string? AlertMinBinding { get; set; }

    /// <summary>
    /// Denotes the parameter bound to provide the value for the Caution maximum limit. Maximum length: 255
    /// </summary>
    public string? CautionMaxBinding { get; set; }

    /// <summary>
    /// Denotes the parameter bound to provide the value for the Caution minimum limit. Maximum length: 255
    /// </summary>
    public string? CautionMinBinding { get; set; }

    /// <summary>
    /// Out of Limits behavior Maximum length: 255
    /// </summary>
    public string? OutOfLimitBhv { get; set; }
}
