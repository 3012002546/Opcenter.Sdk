namespace Opcenter.Sdk.MasterData.Entitys.Types.ATN_MS.Reading;

/// <summary>
/// Indicates if the time represented is based on local time, Coordinated Universal Time (UTC) or neither.
/// </summary>
public enum TagDateTimeKind
{
    /// <summary>
    /// The time represented is not specified as either local timer or Coordinated Universal Time (UTC).
    /// </summary>
    Unspecified,

    /// <summary>
    /// The time represented is local time.
    /// </summary>
    Local,

    /// <summary>
    /// The time represented is Coordinated Universal Time (UTC).
    /// </summary>
    Utc
}
