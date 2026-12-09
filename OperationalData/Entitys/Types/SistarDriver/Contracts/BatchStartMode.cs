namespace Opcenter.Sdk.OperationalData.Entitys.Types.SistarDriver.Contracts;

/// <summary>
/// Defines the BatchStartMode values used by Opcenter.
/// </summary>
public enum BatchStartMode
{
    /// <summary>
    /// The Opcenter Immediate value.
    /// </summary>
    Immediate = 1,

    /// <summary>
    /// The Opcenter StartTime value.
    /// </summary>
    StartTime,

    /// <summary>
    /// The Opcenter ByEvent value.
    /// </summary>
    ByEvent,

    /// <summary>
    /// The Opcenter StartTimeAuto value.
    /// </summary>
    StartTimeAuto
}
