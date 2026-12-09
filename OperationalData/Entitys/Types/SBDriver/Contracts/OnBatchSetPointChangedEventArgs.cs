namespace Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

/// <summary>
/// Represents the OnBatchSetPointChangedEventArgs value used by Opcenter.
/// </summary>
public class OnBatchSetPointChangedEventArgs
{
    /// <summary>
    /// The Opcenter BatchDetails input field.
    /// </summary>
    public BatchDetailProperties? BatchDetails { get; set; }

    /// <summary>
    /// The Opcenter NotificationTime input field.
    /// </summary>
    public DateTimeOffset? NotificationTime { get; set; }

    /// <summary>
    /// The Opcenter Parameters input field.
    /// </summary>
    public List<ParameterGet>? Parameters { get; set; }
}
