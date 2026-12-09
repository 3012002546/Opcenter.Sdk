namespace Opcenter.Sdk.OperationalData.Entitys.Types.SistarDriver.Contracts;

/// <summary>
/// Represents the ChangeBatchStatusArgs value used by Opcenter.
/// </summary>
public class ChangeBatchStatusArgs
{
    /// <summary>
    /// The Opcenter BatchIdentifier input field.
    /// </summary>
    public BatchIdentifier? BatchIdentifier { get; set; }

    /// <summary>
    /// The Opcenter BatchStatus input field.
    /// </summary>
    public BatchStatus BatchStatus { get; set; }
}
