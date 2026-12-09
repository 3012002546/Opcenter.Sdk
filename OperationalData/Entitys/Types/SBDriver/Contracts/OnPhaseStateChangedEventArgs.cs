namespace Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

/// <summary>
/// Represents the OnPhaseStateChangedEventArgs value used by Opcenter.
/// </summary>
public class OnPhaseStateChangedEventArgs
{
    /// <summary>
    /// The Opcenter Announcement input field.
    /// </summary>
    public bool Announcement { get; set; }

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
    /// The Opcenter RupContId input field. Maximum length: 255.
    /// </summary>
    public string RupContId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter RopContId input field. Maximum length: 255.
    /// </summary>
    public string RopContId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter RopActivationCounter input field. Maximum length: 255.
    /// </summary>
    public string RopActivationCounter { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter PhaseName input field. Maximum length: 255.
    /// </summary>
    public string PhaseName { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter PhaseDescription input field.
    /// </summary>
    public string PhaseDescription { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter PhaseActivationCounter input field. Maximum length: 255.
    /// </summary>
    public string PhaseActivationCounter { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter PhaseTermId input field. Maximum length: 255.
    /// </summary>
    public string PhaseTermId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter UnitName input field. Maximum length: 255.
    /// </summary>
    public string UnitName { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter HasParameter input field.
    /// </summary>
    public bool HasParameter { get; set; }

    /// <summary>
    /// The Opcenter PhaseExecuteType input field. Maximum length: 255.
    /// </summary>
    public string PhaseExecuteType { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter OldPhaseState input field. Maximum length: 255.
    /// </summary>
    public string OldPhaseState { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter OldPhaseStateExtended input field.
    /// </summary>
    public string OldPhaseStateExtended { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter CurrentPhaseState input field. Maximum length: 255.
    /// </summary>
    public string CurrentPhaseState { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter CurrentPhaseStateExtended input field.
    /// </summary>
    public string CurrentPhaseStateExtended { get; set; } = string.Empty;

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
