namespace Opcenter.Sdk.OperationalData.Entitys.Types.SistarDriver.Contracts;

/// <summary>
/// Represents the GetBatchDetailProperties value used by Opcenter.
/// </summary>
public class GetBatchDetailProperties
{
    /// <summary>
    /// The Opcenter LineName input field.
    /// </summary>
    public string? LineName { get; set; }

    /// <summary>
    /// The Opcenter LineNo input field.
    /// </summary>
    public int? LineNo { get; set; }

    /// <summary>
    /// The Opcenter ProductName input field.
    /// </summary>
    public string? ProductName { get; set; }

    /// <summary>
    /// The Opcenter ProductId input field.
    /// </summary>
    public long? ProductId { get; set; }

    /// <summary>
    /// The Opcenter BatchStartMode input field.
    /// </summary>
    public BatchStartMode? BatchStartMode { get; set; }

    /// <summary>
    /// The Opcenter BatchStatus input field.
    /// </summary>
    public string? BatchStatus { get; set; }

    /// <summary>
    /// The Opcenter Size input field.
    /// </summary>
    public decimal? Size { get; set; }

    /// <summary>
    /// The Opcenter CreationTime input field.
    /// </summary>
    public DateTimeOffset? CreationTime { get; set; }

    /// <summary>
    /// The Opcenter PlannedStartTime input field.
    /// </summary>
    public DateTimeOffset? PlannedStartTime { get; set; }

    /// <summary>
    /// The Opcenter ActualStartTime input field.
    /// </summary>
    public DateTimeOffset? ActualStartTime { get; set; }

    /// <summary>
    /// The Opcenter ActualEndTime input field.
    /// </summary>
    public DateTimeOffset? ActualEndTime { get; set; }

    /// <summary>
    /// The Opcenter LastModificationTime input field.
    /// </summary>
    public DateTimeOffset? LastModificationTime { get; set; }

    /// <summary>
    /// The Opcenter BatchIdentifier input field.
    /// </summary>
    public BatchIdentifier? BatchIdentifier { get; set; }
}
