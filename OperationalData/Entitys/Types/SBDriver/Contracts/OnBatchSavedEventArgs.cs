namespace Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

/// <summary>
/// Represents the OnBatchSavedEventArgs value used by Opcenter.
/// </summary>
public class OnBatchSavedEventArgs
{
    /// <summary>
    /// The Opcenter BatchDetails input field.
    /// </summary>
    public BatchDetailProperties? BatchDetails { get; set; }

    /// <summary>
    /// The Opcenter NotificationTime input field.
    /// </summary>
    public DateTimeOffset? NotificationTime { get; set; }
}
