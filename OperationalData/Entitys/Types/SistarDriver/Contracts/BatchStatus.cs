namespace Opcenter.Sdk.OperationalData.Entitys.Types.SistarDriver.Contracts;

/// <summary>
/// Defines the BatchStatus values used by Opcenter.
/// </summary>
public enum BatchStatus
{
    /// <summary>
    /// The Opcenter Locked value.
    /// </summary>
    Locked = 1,

    /// <summary>
    /// The Opcenter ReadyForRelease value.
    /// </summary>
    ReadyForRelease,

    /// <summary>
    /// The Opcenter Released value.
    /// </summary>
    Released
}
