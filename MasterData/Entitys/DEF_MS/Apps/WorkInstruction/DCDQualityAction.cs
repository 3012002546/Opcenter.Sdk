namespace Opcenter.Sdk.MasterData.Entitys.DEF_MS.Apps.WorkInstruction;

/// <summary>
/// Represents the DCDQualityAction entity in the WorkInstruction App.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public class DCDQualityAction : Entity<DCDQualityAction>
{
    /// <summary>
    /// The Opcenter NId field.
    /// </summary>
    public string? NId { get; set; }

    /// <summary>
    /// The Opcenter Name field.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The Opcenter Description field.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The Opcenter DueDate field.
    /// </summary>
    public DateTimeOffset? DueDate { get; set; }

    /// <summary>
    /// The Opcenter Type field.
    /// </summary>
    public global::Opcenter.Sdk.MasterData.Entitys.Types.DEF_MS.Reading.QualityActionType? Type { get; set; }

    /// <summary>
    /// The Opcenter IsSystemDefined field.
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
