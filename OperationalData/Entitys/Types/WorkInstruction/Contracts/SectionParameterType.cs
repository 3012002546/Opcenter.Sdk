namespace Opcenter.Sdk.OperationalData.Entitys.Types.WorkInstruction.Contracts;

/// <summary>
/// Contains the information of a Work Instruction Section
/// </summary>
public class SectionParameterType
{
    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? Title { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public bool IsCompleted { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? CompletedBy { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public int Sequence { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public List<StepParameterType>? Steps { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public Guid WorkInstruction_Id { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public Guid Id { get; set; }
}
