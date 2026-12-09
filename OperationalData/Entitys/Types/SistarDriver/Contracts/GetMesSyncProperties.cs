namespace Opcenter.Sdk.OperationalData.Entitys.Types.SistarDriver.Contracts;

/// <summary>
/// Represents the GetMesSyncProperties value used by Opcenter.
/// </summary>
public class GetMesSyncProperties
{
    /// <summary>
    /// The Opcenter ProductName input field.
    /// </summary>
    public string? ProductName { get; set; }

    /// <summary>
    /// The Opcenter ProductId input field.
    /// </summary>
    public long? ProductId { get; set; }

    /// <summary>
    /// The Opcenter CreationTime input field.
    /// </summary>
    public DateTimeOffset? CreationTime { get; set; }

    /// <summary>
    /// The Opcenter ActualStartTime input field.
    /// </summary>
    public DateTimeOffset? ActualStartTime { get; set; }

    /// <summary>
    /// The Opcenter BatchIdentifier input field.
    /// </summary>
    public BatchIdentifier? BatchIdentifier { get; set; }

    /// <summary>
    /// The Opcenter ControlStrategy input field.
    /// </summary>
    public string? ControlStrategy { get; set; }

    /// <summary>
    /// The Opcenter EopId input field.
    /// </summary>
    public int? EopId { get; set; }

    /// <summary>
    /// The Opcenter EopName input field.
    /// </summary>
    public string? EopName { get; set; }

    /// <summary>
    /// The Opcenter EventTime input field.
    /// </summary>
    public DateTimeOffset? EventTime { get; set; }

    /// <summary>
    /// The Opcenter IsBlocking input field.
    /// </summary>
    public bool IsBlocking { get; set; }

    /// <summary>
    /// The Opcenter RopId input field.
    /// </summary>
    public int? RopId { get; set; }

    /// <summary>
    /// The Opcenter UnblockParamId input field.
    /// </summary>
    public int? UnblockParamId { get; set; }

    /// <summary>
    /// The Opcenter UnitId input field.
    /// </summary>
    public int? UnitId { get; set; }

    /// <summary>
    /// The Opcenter UnitName input field.
    /// </summary>
    public string? UnitName { get; set; }
}
