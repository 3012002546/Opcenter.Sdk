using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.WI_OP.Entities;

/// <summary>
/// Defines the limits of a Work Instruction Step Item at runtime.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public class WorkInstructionStepItemLimit : Entity<WorkInstructionStepItemLimit>
{
    /// <summary>
    /// The natural key identifier of the Work Instruction Step Item for which the limits are defined. Maximum
    /// length: 255 Part of the logical key in the Opcenter model.
    /// </summary>
    public string ItemNId { get; set; } = string.Empty;

    /// <summary>
    /// The expected value for the Work Instruction Step Item. Maximum length: 255
    /// </summary>
    public string? Target { get; set; }

    /// <summary>
    /// Denotes the parameter bound to provide the value for the target limit. Maximum length: 255
    /// </summary>
    public string? TargetBinding { get; set; }

    /// <summary>
    /// The low limit for the value of Work Instruction Step Item. Maximum length: 255
    /// </summary>
    public string? LowLimit { get; set; }

    /// <summary>
    /// Denotes the parameter bound to provide the value for the low limit. Maximum length: 255
    /// </summary>
    public string? LowLimitBinding { get; set; }

    /// <summary>
    /// The high limit for the value of Work Instruction Step Item. Maximum length: 255
    /// </summary>
    public string? HighLimit { get; set; }

    /// <summary>
    /// Denotes the parameter bound to provide the value for the high limit. Maximum length: 255
    /// </summary>
    public string? HighLimitBinding { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public WorkInstructionStepItem? WorkInstructionStepItem { get; set; }

    /// <summary>
    /// The Alert minimum limit for the value of Work Instruction Step Item. Maximum length: 255
    /// </summary>
    public string? AlertMin { get; set; }

    /// <summary>
    /// Denotes the parameter bound to provide the value for the Alert minimum limit. Maximum length: 255
    /// </summary>
    public string? AlertMinBinding { get; set; }

    /// <summary>
    /// The Caution minimum limit for the value of Work Instruction Step Item. Maximum length: 255
    /// </summary>
    public string? CautionMin { get; set; }

    /// <summary>
    /// Denotes the parameter bound to provide the value for the Caution minimum limit. Maximum length: 255
    /// </summary>
    public string? CautionMinBinding { get; set; }

    /// <summary>
    /// The Caution maximum limit for the value of Work Instruction Step Item. Maximum length: 255
    /// </summary>
    public string? CautionMax { get; set; }

    /// <summary>
    /// Denotes the parameter bound to provide the value for the Caution maximum limit. Maximum length: 255
    /// </summary>
    public string? CautionMaxBinding { get; set; }

    /// <summary>
    /// The Alert maximum limit for the value of Work Instruction Step Item. Maximum length: 255
    /// </summary>
    public string? AlertMax { get; set; }

    /// <summary>
    /// Denotes the parameter bound to provide the value for the Alert maximum limit. Maximum length: 255
    /// </summary>
    public string? AlertMaxBinding { get; set; }

    /// <summary>
    /// Out of Limits behavior Maximum length: 255
    /// </summary>
    public string? OutOfLimitBhv { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by WorkInstructionStepItem.
    /// </summary>
    public Guid? WorkInstructionStepItem_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related WorkInstructionStepItem used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? WorkInstructionStepItem_IsDeleted { get; set; }
}
