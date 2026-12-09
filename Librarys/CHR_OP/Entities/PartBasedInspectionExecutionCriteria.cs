namespace Opcenter.Sdk.Librarys.CHR_OP.Entities;

/// <summary>
/// [Temporary] The criteria for the Part Based Inspection Execution.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public class PartBasedInspectionExecutionCriteria : Entity<PartBasedInspectionExecutionCriteria>
{
    /// <summary>
    /// The natural identifier of the Part Based Inspection Execution Criteria. Maximum length: 255 Part of
    /// the logical key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name of the Part Based Inspection Execution Criteria.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The description of the Part Based Inspection Execution Criteria.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The Opcenter TimeBasedInspectionExecutionEngine field.
    /// </summary>
    public List<TimeBasedInspectionExecutionEngine>? TimeBasedInspectionExecutionEngine { get; set; }

    /// <summary>
    /// The Opcenter InspectionExecutionEngine field.
    /// </summary>
    [PublishedIn(OpcenterApps.WorkInstruction)]
    public List<InspectionExecutionEngine>? InspectionExecutionEngine { get; set; }
}
