namespace Opcenter.Sdk.OperationalData.Entitys.CHR_OP;

/// <summary>
/// Detected failure of a Runtime Characteristic Representation.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public class VisualDetectedFailure : Entity<VisualDetectedFailure>
{
    /// <summary>
    /// The number of the detected failures.
    /// </summary>
    public int? Count { get; set; }

    /// <summary>
    /// Natural identifier of the failures association. Maximum length: 255
    /// </summary>
    public string? FailureNId { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public InspectionSample? InspectionSample { get; set; }

    /// <summary>
    /// Timestamp of the latest measured value.
    /// </summary>
    public DateTimeOffset? Timestamp { get; set; }

    /// <summary>
    /// The user who performed the last value update. Maximum length: 255
    /// </summary>
    public string? User { get; set; }

    /// <summary>
    /// Natural identifier of the related Material Tracking Unit. Maximum length: 255
    /// </summary>
    public string? MTUNId { get; set; }

    /// <summary>
    /// [Deprecated] The coordinates where the detected failures have been found. Maximum length: 4096
    /// </summary>
    public string? Coords { get; set; }

    /// <summary>
    /// Flag used to confirm whether the visual detected failure is in fact a failure. Default: false
    /// </summary>
    public bool? IsNoFailure { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public global::Opcenter.Sdk.MasterData.Entitys.Types.CHR_MS.Reading.CharacteristicType CharacteristicType { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by InspectionSample.
    /// </summary>
    public Guid? InspectionSample_Id { get; set; }
}
