using Opcenter.Sdk.MasterData.Entitys.Types.ATN_MS.Reading;

namespace Opcenter.Sdk.MasterData.Entitys.ATN_MS;

/// <summary>
/// Defines the cycle used to poll the value of the external tag.
/// </summary>
[OpcenterApp(OpcenterApps.Automation)]
public class AcquisitionCycle : Entity<AcquisitionCycle>
{
    /// <summary>
    /// The Opcenter Revision field.
    /// </summary>
    public string? Revision { get; set; }

    /// <summary>
    /// The Opcenter SourceRevision field.
    /// </summary>
    public string? SourceRevision { get; set; }

    /// <summary>
    /// The Opcenter IsCurrent field.
    /// </summary>
    public bool IsCurrent { get; set; }

    /// <summary>
    /// The natural key identifier of the Acquisition Cycle. Maximum length: 255 Part of the logical key in
    /// the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// Additional information on the Acquisition Cycle.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Date and time when the acquisition cycle starts.
    /// </summary>
    public DateTimeOffset? StartOn { get; set; }

    /// <summary>
    /// The activation status of the Acquisition Cycle.
    /// </summary>
    public ActivationStatus_Siemens_SimaticIT_MasterData_ATN_MS_MSModel_Types? ActivationStatus { get; set; }

    /// <summary>
    /// Interval at which the samples are taken. It is specified in milliseconds.
    /// </summary>
    public int Interval { get; set; }

    /// <summary>
    /// Specifies if the time of the acquisition cycle is based on local time or Coordinated Universal Time
    /// (UTC). Default: Unspecified
    /// </summary>
    public TagDateTimeKind StartingTimeKind { get; set; }
}
