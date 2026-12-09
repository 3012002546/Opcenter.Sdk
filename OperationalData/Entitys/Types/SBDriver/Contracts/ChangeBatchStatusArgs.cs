namespace Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

/// <summary>
/// Represents the ChangeBatchStatusArgs value used by Opcenter.
/// </summary>
public class ChangeBatchStatusArgs
{
    /// <summary>
    /// The Opcenter BatchState input field. Maximum length: 255.
    /// </summary>
    public string BatchState { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter BatchHandle input field. Maximum length: 255.
    /// </summary>
    public string? BatchHandle { get; set; }

    /// <summary>
    /// The Opcenter BatchOrder input field. Maximum length: 255.
    /// </summary>
    public string? BatchOrder { get; set; }

    /// <summary>
    /// The Opcenter BatchOrderCategory input field. Maximum length: 255.
    /// </summary>
    public string? BatchOrderCategory { get; set; }

    /// <summary>
    /// The Opcenter BatchName input field. Maximum length: 255.
    /// </summary>
    public string? BatchName { get; set; }
}
