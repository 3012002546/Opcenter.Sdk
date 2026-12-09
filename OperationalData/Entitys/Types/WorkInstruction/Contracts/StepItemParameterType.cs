namespace Opcenter.Sdk.OperationalData.Entitys.Types.WorkInstruction.Contracts;

/// <summary>
/// Contains the information of Step Items for a particular step
/// </summary>
public class StepItemParameterType
{
    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? ItemNId { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? StepNId { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? ItemValue { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? DataType { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? Binding { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? Label { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? Caption { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? UIControl { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public bool? IsCompleted { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public bool? IsRequired { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public bool IsReadOnly { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? UoM { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? Format { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? DefaultValue { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public int? InstanceNumber { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public DateTimeOffset? ExecutionDate { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? CompletedBy { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public bool? IsModifiable { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public bool? IsForceBlank { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public bool? IsOutOfSpec { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public int? Length { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public DateTimeOffset? LastValueUpdatedOn { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public global::Opcenter.Sdk.OperationalData.Entitys.Types.WI_OP.Contracts.AcquisitionType AcquisitionBehavior { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public List<StepItemLimitParameterType>? Limit { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public Guid WorkInstructionStep_Id { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? Placeholder { get; set; }
}
