namespace Opcenter.Sdk.OperationalData.Entitys.Types.SistarDriver.Contracts;

/// <summary>
/// Represents the OnMaterialMovementEventArgs value used by Opcenter.
/// </summary>
public class OnMaterialMovementEventArgs
{
    /// <summary>
    /// The Opcenter MessageHeader input field.
    /// </summary>
    public MessageHeaderEventArgs? MessageHeader { get; set; }

    /// <summary>
    /// The Opcenter NotificationTime input field.
    /// </summary>
    public DateTimeOffset? NotificationTime { get; set; }

    /// <summary>
    /// The Opcenter Source input field.
    /// </summary>
    public MoveIdentifier? Source { get; set; }

    /// <summary>
    /// The Opcenter Target input field.
    /// </summary>
    public MoveIdentifier? Target { get; set; }

    /// <summary>
    /// The Opcenter MaterialId input field.
    /// </summary>
    public int? MaterialId { get; set; }

    /// <summary>
    /// The Opcenter MaterialName input field.
    /// </summary>
    public string? MaterialName { get; set; }

    /// <summary>
    /// The Opcenter UoMId input field.
    /// </summary>
    public int? UoMId { get; set; }

    /// <summary>
    /// The Opcenter UoMName input field.
    /// </summary>
    public string? UoMName { get; set; }

    /// <summary>
    /// The Opcenter StartTime input field.
    /// </summary>
    public DateTimeOffset? StartTime { get; set; }

    /// <summary>
    /// The Opcenter EndTime input field.
    /// </summary>
    public DateTimeOffset? EndTime { get; set; }

    /// <summary>
    /// The Opcenter QtyActual input field.
    /// </summary>
    public decimal? QtyActual { get; set; }

    /// <summary>
    /// The Opcenter QtySetpoint input field.
    /// </summary>
    public decimal? QtySetpoint { get; set; }
}
