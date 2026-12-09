namespace Opcenter.Sdk.OperationalData.Entitys.Types.SistarDriver.Contracts;

/// <summary>
/// Represents the OnBatchUpdateEventArgs value used by Opcenter.
/// </summary>
public class OnBatchUpdateEventArgs
{
    /// <summary>
    /// The Opcenter BatchDetails input field.
    /// </summary>
    public GetBatchDetailProperties? BatchDetails { get; set; }

    /// <summary>
    /// The Opcenter NotificationTime input field.
    /// </summary>
    public DateTimeOffset? NotificationTime { get; set; }

    /// <summary>
    /// The Opcenter MessageHeader input field.
    /// </summary>
    public MessageHeaderEventArgs? MessageHeader { get; set; }

    /// <summary>
    /// The Opcenter Parameters input field.
    /// </summary>
    public List<SistarGetParameter>? Parameters { get; set; }
}
