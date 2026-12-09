namespace Opcenter.Sdk.OperationalData.Entitys.Types.TSK_OP.Contracts;

/// <summary>
/// Represents the TaskActionEventArgs value used by Opcenter.
/// </summary>
public class TaskActionEventArgs
{
    /// <summary>
    /// The Opcenter ActionName input field. Maximum length: 255.
    /// </summary>
    public string ActionName { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter UserName input field. Maximum length: 255.
    /// </summary>
    public string UserName { get; set; } = string.Empty;
}
