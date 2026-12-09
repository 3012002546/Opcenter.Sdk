namespace Opcenter.Sdk.MasterData.Entitys.CHR_MS.Apps.PICore;

/// <summary>
/// Bill of Quality allows to create and manage an inspection plan with list of Inspection Operations, so that
/// during the execution based on the configuration you can execute the Quality activities.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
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
    public bool IsCurrent { get; set; }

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
}
