namespace Opcenter.Sdk.OperationalData.Entitys.Types.CHR_OP.Contracts;

/// <summary>
/// Represents the CandidateSerialInfo value used by Opcenter.
/// </summary>
public class CandidateSerialInfo
{
    /// <summary>
    /// The Opcenter ContainerNId input field. Maximum length: 255.
    /// </summary>
    public string ContainerNId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter Serial input field.
    /// </summary>
    public List<string> Serial { get; set; } = null!;

    /// <summary>
    /// The Opcenter NumberOfInspections input field.
    /// </summary>
    public int? NumberOfInspections { get; set; }
}
