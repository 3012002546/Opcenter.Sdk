using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.LBM_MS.Entities;

/// <summary>
/// Defines a Label Template.
/// </summary>
[OpcenterApp(OpcenterApps.Label)]
public class LabelTemplate : Entity<LabelTemplate>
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
    public LabelType? LabelType { get; set; }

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
    public LabelPrinter? DefaultLabelPrinter { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by SourceFile.
    /// </summary>
    public global::Opcenter.Sdk.Librarys.Foundation.File? SourceFile_Id { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by SourceFile_Id.
    /// </summary>
    public Guid? SourceFile_Id_Id { get; set; }

    /// <summary>
    /// The encoding to be used for the Label Template.
    /// </summary>
    public global::Opcenter.Sdk.Librarys.LBM_MS.Reading.Encoding? Encoding { get; set; }

    /// <summary>
    /// A flag which determines the default Label Template for a Label Type. Default: false
    /// </summary>
    public bool? IsDefault { get; set; }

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
    public List<LabelPrinter>? LabelPrinter { get; set; }

    /// <summary>
    /// The logical deletion value of the related LabelType used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? LabelType_IsDeleted { get; set; }

    /// <summary>
    /// The logical deletion value of the related LabelPrinter used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? DefaultLabelPrinter_IsDeleted { get; set; }
}
