namespace Opcenter.Sdk.Librarys.CHR_MS.Entities;

/// <summary>
/// Defines the properties of Bill of Quality
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public class BillOfQuality : Entity<BillOfQuality>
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
    public bool? IsCurrent { get; set; }

    /// <summary>
    /// Natural Identifier of BillOfQuality. Maximum length: 255 Part of the logical key in the Opcenter
    /// model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// Name of BillOfQuality. Maximum length: 255
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Description of BillOfQuality. Maximum length: 255
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The Opcenter BoQInspectionOperationLink field.
    /// </summary>
    [PublishedIn(OpcenterApps.WorkInstruction)]
    public List<BoQInspectionOperationLink>? BoQInspectionOperationLink { get; set; }
}
