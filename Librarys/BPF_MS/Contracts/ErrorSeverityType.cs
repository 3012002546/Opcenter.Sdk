namespace Opcenter.Sdk.Librarys.BPF_MS.Contracts;

/// <summary>
/// Indicates the severity of the message.
/// </summary>
public enum ErrorSeverityType
{
    /// <summary>
    /// The check was not successful and the model cannot be executed.
    /// </summary>
    Error,

    /// <summary>
    /// The check was not successful but the model could proceed. A runtime error may occur.
    /// </summary>
    Warning
}
