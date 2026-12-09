namespace Opcenter.Sdk.MasterData.Entitys.DEF_MS.Apps.WorkInstruction;

/// <summary>
/// Represents the quality action
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public class QualityAction : Entity<QualityAction>
{
    /// <summary>
    /// The primary key identifier of the QualityAction Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the QualityAction
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the QualityAction.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Due Date of the QualityAction. For future use.
    /// </summary>
    public DateTimeOffset? DueDate { get; set; }

    /// <summary>
    /// The type of the QualityAction
    /// </summary>
    public global::Opcenter.Sdk.MasterData.Entitys.Types.DEF_MS.Reading.QualityActionType? Type { get; set; }

    /// <summary>
    /// Flag indicating if the Quality Action has been created by the system. If set to true, the Unit of
    /// Measure cannot be deleted. Default: false
    /// </summary>
    public bool? IsSystemDefined { get; set; }

    /// <summary>
    /// The Opcenter SubAction field.
    /// </summary>
    public List<QualitySubAction>? SubAction { get; set; }

    /// <summary>
    /// The Opcenter Failures field.
    /// </summary>
    public List<Failure>? Failures { get; set; }
}
