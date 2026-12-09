namespace Opcenter.Sdk.Librarys.CHR_OP.Entities;

/// <summary>
/// [Temporary] The Containers associated with the Inspection Execution Engine.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public class PartBasedChrReprContainer : Entity<PartBasedChrReprContainer>
{
    /// <summary>
    /// The natural identifier of the related Container. Maximum length: 255
    /// </summary>
    public string? ContainerNId { get; set; }

    /// <summary>
    /// The Opcenter TimeBasedInspectionExecutionEngine field.
    /// </summary>
    public List<TimeBasedInspectionExecutionEngine>? TimeBasedInspectionExecutionEngine { get; set; }

    /// <summary>
    /// The Opcenter Serials field.
    /// </summary>
    [PublishedIn(OpcenterApps.WorkInstruction)]
    public List<CandidateSerial>? Serials { get; set; }

    /// <summary>
    /// The Opcenter InspectionExecutionEngines field.
    /// </summary>
    [PublishedIn(OpcenterApps.WorkInstruction)]
    public List<InspectionExecutionEngine>? InspectionExecutionEngines { get; set; }
}
