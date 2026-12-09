namespace Opcenter.Sdk.MasterData.Entitys.LBM_MS.Apps.MaterialLabeling;

/// <summary>
/// Defines a Label Printer.
/// </summary>
[OpcenterApp(OpcenterApps.MaterialLabeling)]
public class MaterialLabeling_LabelPrinter : Entity<MaterialLabeling_LabelPrinter>
{
    /// <summary>
    /// The natural key identifier of the Label Printer. Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// Additional information on the Label Printer.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Additional Label Printer system information. Maximum length: 255
    /// </summary>
    public string? LabelingSystemInformation { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public List<MaterialLabeling_LabelTemplate>? LabelTemplate { get; set; }

    /// <summary>
    /// The name assigned to the Label Printer.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The type of printing action to be made.
    /// </summary>
    public global::Opcenter.Sdk.MasterData.Entitys.Types.LBM_MS.Reading.LabelingSystemType LabelingSystem { get; set; }
}
