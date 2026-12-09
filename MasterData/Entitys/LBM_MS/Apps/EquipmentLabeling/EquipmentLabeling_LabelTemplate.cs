namespace Opcenter.Sdk.MasterData.Entitys.LBM_MS.Apps.EquipmentLabeling;

/// <summary>
/// Defines a Label Template.
/// </summary>
[OpcenterApp(OpcenterApps.EquipmentLabeling)]
public class EquipmentLabeling_LabelTemplate : Entity<EquipmentLabeling_LabelTemplate>
{
    /// <summary>
    /// The natural key identifier of the Label Template. Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// Additional information on the Label Template.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Character which will be considered as a start delimiter for the Label Template's properties. Maximum
    /// length: 1
    /// </summary>
    public string? TagBeginDelimiter { get; set; }

    /// <summary>
    /// Character which will be considered as an end delimiter for the Label Template's properties. Maximum
    /// length: 1
    /// </summary>
    public string? TagEndDelimiter { get; set; }

    /// <summary>
    /// The name assigned to the Label Template.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public EquipmentLabeling_LabelType? LabelType { get; set; }

    /// <summary>
    /// The Label Template source file name Maximum length: 255
    /// </summary>
    public string? SourceFileName { get; set; }

    /// <summary>
    /// Defines the formatting culture for the Label Template. Maximum length: 255
    /// </summary>
    public string? FormattingCulture { get; set; }

    /// <summary>
    /// A navigation property to access the related default Label Printer.
    /// </summary>
    public EquipmentLabeling_LabelPrinter? DefaultLabelPrinter { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by SourceFile.
    /// </summary>
    public global::Opcenter.Sdk.MasterData.Entitys.Types.Foundation.File? SourceFile_Id { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by SourceFile_Id.
    /// </summary>
    public Guid? SourceFile_Id_Id { get; set; }

    /// <summary>
    /// The encoding to be used for the Label Template.
    /// </summary>
    public global::Opcenter.Sdk.MasterData.Entitys.Types.LBM_MS.Reading.Encoding Encoding { get; set; }

    /// <summary>
    /// A flag which determines the default Label Template for a Label Type. Default: false
    /// </summary>
    public bool IsDefault { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by LabelType.
    /// </summary>
    public Guid? LabelType_Id { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by DefaultLabelPrinter.
    /// </summary>
    public Guid? DefaultLabelPrinter_Id { get; set; }

    /// <summary>
    /// The Opcenter LabelPrinter field.
    /// </summary>
    public List<EquipmentLabeling_LabelPrinter>? LabelPrinter { get; set; }
}
