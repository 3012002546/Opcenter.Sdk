using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.WI_OP.Entities;

/// <summary>
/// Defines the properties of a data collection Work Instruction Step at runtime.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public class WorkInstructionStepItem : Entity<WorkInstructionStepItem>
{
    /// <summary>
    /// The natural key identifier of the Work Instruction Item. Maximum length: 255 Part of the logical key
    /// in the Opcenter model.
    /// </summary>
    public string ItemNId { get; set; } = string.Empty;

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public WorkInstructionStep? WorkInstructionStep { get; set; }

    /// <summary>
    /// The natural key identifier of the Work Instruction Step to which the Work Instruction Step Item
    /// belongs. Maximum length: 255 Part of the logical key in the Opcenter model.
    /// </summary>
    public string StepNId { get; set; } = string.Empty;

    /// <summary>
    /// The value of the Work Instruction Step Item. Maximum length: 2147483647
    /// </summary>
    public string? ItemValue { get; set; }

    /// <summary>
    /// The data type of the Work Instruction Step Item value. Maximum length: 255
    /// </summary>
    public string? DataType { get; set; }

    /// <summary>
    /// Denotes the parameter used for binding. Maximum length: 255
    /// </summary>
    public string? Binding { get; set; }

    /// <summary>
    /// Label of the Work Instruction Step Item. Maximum length: 255
    /// </summary>
    public string? Label { get; set; }

    /// <summary>
    /// Caption for the Work Instruction Step Item. Maximum length: 255
    /// </summary>
    public string? Caption { get; set; }

    /// <summary>
    /// The UI element to represent the Work Instruction Step Item at runtime. Maximum length: 255
    /// </summary>
    public string? UIControl { get; set; }

    /// <summary>
    /// Indicates whether the Work Instruction Step Item is mandatory to be filled (True) or not (False).
    /// </summary>
    public bool? IsRequired { get; set; }

    /// <summary>
    /// Defines if at runtime the value of the Work Instruction Step Item can be modified or not by the
    /// operator.
    /// </summary>
    public bool? IsReadOnly { get; set; }

    /// <summary>
    /// The UoM of the Work Instruction Step Item when it's data type represents a quantity. Maximum length:
    /// 255
    /// </summary>
    public string? UoM { get; set; }

    /// <summary>
    /// Denotes the formatting specifications for a numeric field. Maximum length: 255
    /// </summary>
    public string? Format { get; set; }

    /// <summary>
    /// The default value of the Work Instruction Step Item given by the author. Maximum length: 255
    /// </summary>
    public string? DefaultValue { get; set; }

    /// <summary>
    /// The date and time of confirmation by the user.
    /// </summary>
    public DateTimeOffset? ExecutionDate { get; set; }

    /// <summary>
    /// Indicates the name of the user who completes the Work Instruction Step Item. Maximum length: 255
    /// </summary>
    public string? CompletedBy { get; set; }

    /// <summary>
    /// Indicates if the Work Instruction Step Item can be modified are not. Default: true
    /// </summary>
    public bool? IsModifiable { get; set; }

    /// <summary>
    /// Indicates if an operator had intentionally given a blank value for the Work Instruction Step Item.
    /// Default: false
    /// </summary>
    public bool? IsForceBlank { get; set; }

    /// <summary>
    /// Indicates if an operator had intentionally given a value beyond limits for the Work Instruction Step
    /// Item at runtime. Default: false
    /// </summary>
    public bool? IsOutOfSpec { get; set; }

    /// <summary>
    /// Indicates the maximum length of the string type Work Instruction Item value. Range: from 1 to 1048576
    /// </summary>
    public int? Length { get; set; }

    /// <summary>
    /// Indicates the last updated date and time of the Work Instruction Step Item value.
    /// </summary>
    public DateTimeOffset? LastValueUpdatedOn { get; set; }

    /// <summary>
    /// Placeholder for the Work Instruction Step Item. Maximum length: 255
    /// </summary>
    public string? Placeholder { get; set; }

    /// <summary>
    /// Flag indicating whether the Work Instruction Step Item has been completed (True) or not (False).
    /// Default: false
    /// </summary>
    public bool? IsCompleted { get; set; }

    /// <summary>
    /// Indicates the instance number. Default: 0
    /// </summary>
    public int? InstanceNumber { get; set; }

    /// <summary>
    /// Indicates the acquisition behaviour of the Work Instruction Step Item. Default: Manual
    /// </summary>
    public global::Opcenter.Sdk.Librarys.WI_OP.Reading.AcquisitionType? AcquisitionBehavior { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by WorkInstructionStep.
    /// </summary>
    public Guid? WorkInstructionStep_Id { get; set; }

    /// <summary>
    /// The Opcenter Limit field.
    /// </summary>
    public List<WorkInstructionStepItemLimit>? Limit { get; set; }

    /// <summary>
    /// The logical deletion value of the related WorkInstructionStep used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? WorkInstructionStep_IsDeleted { get; set; }
}
