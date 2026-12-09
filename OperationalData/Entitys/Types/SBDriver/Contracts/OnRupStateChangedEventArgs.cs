namespace Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

/// <summary>
/// Represents the OnRupStateChangedEventArgs value used by Opcenter.
/// </summary>
public class OnRupStateChangedEventArgs
{
    /// <summary>
    /// The Opcenter BatchHandle input field. Maximum length: 255.
    /// </summary>
    public string BatchHandle { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter BatchName input field. Maximum length: 255.
    /// </summary>
    public string BatchName { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter OrderName input field. Maximum length: 255.
    /// </summary>
    public string OrderName { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter OrderCategoryName input field. Maximum length: 255.
    /// </summary>
    public string OrderCategoryName { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter RupName input field. Maximum length: 255.
    /// </summary>
    public string RupName { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter RupDescription input field.
    /// </summary>
    public string RupDescription { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter ContId input field. Maximum length: 255.
    /// </summary>
    public string ContId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter ActivationCounter input field. Maximum length: 255.
    /// </summary>
    public string ActivationCounter { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter UnitName input field. Maximum length: 255.
    /// </summary>
    public string UnitName { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter OldState input field. Maximum length: 255.
    /// </summary>
    public string OldState { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter OldStateExtended input field.
    /// </summary>
    public string OldStateExtended { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter CurrentState input field. Maximum length: 255.
    /// </summary>
    public string CurrentState { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter CurrentStateExtended input field.
    /// </summary>
    public string CurrentStateExtended { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter NotificationTime input field.
    /// </summary>
    public DateTimeOffset? NotificationTime { get; set; }

    /// <summary>
    /// The Opcenter Parameters input field.
    /// </summary>
    public List<ParameterGet>? Parameters { get; set; }

    /// <summary>
    /// The Opcenter PCellName input field. Maximum length: 255.
    /// </summary>
    public string PCellName { get; set; } = string.Empty;
}
