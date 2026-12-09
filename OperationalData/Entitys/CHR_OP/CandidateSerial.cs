namespace Opcenter.Sdk.OperationalData.Entitys.CHR_OP;

/// <summary>
/// Contains the Serial on which inspection will be executed.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public class CandidateSerial : Entity<CandidateSerial>
{
    /// <summary>
    /// The natural identifier of the Serial. Maximum length: 255
    /// </summary>
    public string? Serial { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public List<PartBasedChrReprContainer>? Containers { get; set; }

    /// <summary>
    /// The number of Inspections to be done on the Material Tracking Unit indicated in the Serial field. The
    /// default NumberOfInspections is 1. Default: 1
    /// </summary>
    public int NumberOfInspections { get; set; }
}
