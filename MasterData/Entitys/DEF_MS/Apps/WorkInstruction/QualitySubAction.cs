namespace Opcenter.Sdk.MasterData.Entitys.DEF_MS.Apps.WorkInstruction;

/// <summary>
/// Represents a QualitySubAction. A GeneralQualityAction may have several QualitySubAction
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public class QualitySubAction : Entity<QualitySubAction>
{
    /// <summary>
    /// The name assigned to the QualitySubAction.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the QualitySubAction.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Due Date of the QualitySubAction. For future use.
    /// </summary>
    public DateTimeOffset? DueDate { get; set; }

    /// <summary>
    /// The primary key identifier of the QualitySubAction Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// -
    /// </summary>
    public QualityAction? Action { get; set; }

    /// <summary>
    /// - Default: false
    /// </summary>
    public bool? IsDefault { get; set; }

    /// <summary>
    /// Flag indicating if the Quality Action has been created by the system. If set to true, the Unit of
    /// Measure cannot be deleted. Default: false
    /// </summary>
    public bool? IsSystemDefined { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Action.
    /// </summary>
    public Guid? Action_Id { get; set; }
}
