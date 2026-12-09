namespace Opcenter.Sdk.MasterData.Entitys.Types.BPF_MS.Contracts;

/// <summary>
/// The result of a consistency check performed on the Process Definition.
/// </summary>
public class CheckResultParameterType
{
    /// <summary>
    /// The numeric code of the check anomaly.
    /// </summary>
    public int ErrorCode { get; set; }

    /// <summary>
    /// The severity of the check anomaly.
    /// </summary>
    public ErrorSeverityType ErrorSeverity { get; set; }

    /// <summary>
    /// The group of check anomalies.
    /// </summary>
    public int ErrorObjectType { get; set; }

    /// <summary>
    /// The error message of the check anomaly. Maximum length: 255
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// The natural key identifier of the Element. Maximum length: 255
    /// </summary>
    public string? ElementNId { get; set; }

    /// <summary>
    /// The unique identifier of the Element. Maximum length: 255
    /// </summary>
    public string? ElementId { get; set; }
}
