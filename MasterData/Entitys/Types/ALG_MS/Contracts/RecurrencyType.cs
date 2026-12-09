namespace Opcenter.Sdk.MasterData.Entitys.Types.ALG_MS.Contracts;

/// <summary>
/// Indicates the type of recurrence for a Schedule.
/// </summary>
public enum RecurrencyType
{
    /// <summary>
    /// The Schedule is set to run on hourly basis.
    /// </summary>
    Hourly,

    /// <summary>
    /// The Schedule is set to run on daily basis.
    /// </summary>
    Daily,

    /// <summary>
    /// The Schedule is set to run on weekly basis.
    /// </summary>
    Weekly
}
