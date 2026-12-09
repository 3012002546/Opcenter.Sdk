namespace Opcenter.Sdk.OperationalData.Entitys.Types.Foundation;

/// <summary>
/// The type of application log message such as Error, Warning, Informational, Verbose or Critical.
/// </summary>
public enum ApplicationLogLevelType
{
    /// <summary>
    /// Represents the Critical type of application log message.
    /// </summary>
    Critical = 1,

    /// <summary>
    /// Represents the Error type of application log message.
    /// </summary>
    Error = 2,

    /// <summary>
    /// Represents the Warning type of application log message.
    /// </summary>
    Warning = 3,

    /// <summary>
    /// Represents the Informational type of application log message.
    /// </summary>
    Informational = 4,

    /// <summary>
    /// Represents the Verbose type of application log message.
    /// </summary>
    Verbose = 5
}
