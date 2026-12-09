namespace Opcenter.Sdk.MasterData.Entitys.Types.ATN_MS.Contracts;

/// <summary>
/// Defines the source of the Time Stamp
/// </summary>
public enum TimeStampMode
{
    /// <summary>
    /// The OPC UA Client provides the timestamp.
    /// </summary>
    None = 1,

    /// <summary>
    /// Only source timestamp must be returned.
    /// </summary>
    Source,

    /// <summary>
    /// Only server timestamp must be returned.
    /// </summary>
    Server,

    /// <summary>
    /// The default behavior.
    /// </summary>
    Both
}
