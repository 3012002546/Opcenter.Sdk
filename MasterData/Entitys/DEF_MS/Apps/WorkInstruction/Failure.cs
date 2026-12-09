namespace Opcenter.Sdk.MasterData.Entitys.DEF_MS.Apps.WorkInstruction;

/// <summary>
/// Failures are potential problems which can occur anywhere in a life cycle of a product or process
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public class Failure : Entity<Failure>
{
    /// <summary>
    /// The Opcenter Revision field.
    /// </summary>
    public string? Revision { get; set; }

    /// <summary>
    /// The Opcenter SourceRevision field.
    /// </summary>
    public string? SourceRevision { get; set; }

    /// <summary>
    /// The Opcenter IsCurrent field.
    /// </summary>
    public bool IsCurrent { get; set; }

    /// <summary>
    /// The primary key identifier of the Failure Maximum length: 255 Part of the logical key in the Opcenter
    /// model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Failure.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Failure.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public List<QualityAction>? QualityActions { get; set; }
}
