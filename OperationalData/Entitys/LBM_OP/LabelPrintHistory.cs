namespace Opcenter.Sdk.OperationalData.Entitys.LBM_OP;

/// <summary>
/// Defines a Label Print History
/// </summary>
[OpcenterApp(OpcenterApps.Label)]
public class LabelPrintHistory : Entity<LabelPrintHistory>
{
    /// <summary>
    /// A flag which determines the current Label Print History entry is a reprint of a previous Label Print
    /// History entry. Default: false
    /// </summary>
    public bool? IsReprint { get; set; }

    /// <summary>
    /// Description of the Label Type used at print.
    /// </summary>
    public string? LabelTypeDescription { get; set; }

    /// <summary>
    /// Natural Id of the Label Template used at print. Maximum length: 255
    /// </summary>
    public string? LabelTemplateNId { get; set; }

    /// <summary>
    /// Name of the Label Template used at print.
    /// </summary>
    public string? LabelTemplateName { get; set; }

    /// <summary>
    /// Description of the Label Template used at print.
    /// </summary>
    public string? LabelTemplateDescription { get; set; }

    /// <summary>
    /// Source File Name of the Label Template used at print. Maximum length: 255
    /// </summary>
    public string? LabelTemplateSourceFileName { get; set; }

    /// <summary>
    /// Formatting Culture of the Label Template used at print. Maximum length: 255
    /// </summary>
    public string? LabelTemplateFormattingCulture { get; set; }

    /// <summary>
    /// The Id of the Label Print History entry which the current Label Print History entry is a reprint of.
    /// </summary>
    public Guid? IsReprintOf { get; set; }

    /// <summary>
    /// Natural Id of the Label Type used at print. Maximum length: 255
    /// </summary>
    public string? LabelTypeNId { get; set; }

    /// <summary>
    /// Name of the Label Type used at print.
    /// </summary>
    public string? LabelTypeName { get; set; }

    /// <summary>
    /// Tag Begin Delimiter of the Label Template used at print. Maximum length: 1
    /// </summary>
    public string? LabelTemplateTagBeginDelimiter { get; set; }

    /// <summary>
    /// Tag End Delimiter of the Label Template used at print. Maximum length: 1
    /// </summary>
    public string? LabelTemplateTagEndDelimiter { get; set; }

    /// <summary>
    /// Description of the Label Printer used at print.
    /// </summary>
    public string? LabelPrinterDescription { get; set; }

    /// <summary>
    /// Natural Id of the Label Printer used at print. Maximum length: 255
    /// </summary>
    public string? LabelPrinterNId { get; set; }

    /// <summary>
    /// Name of the Label Printer used at print.
    /// </summary>
    public string? LabelPrinterName { get; set; }

    /// <summary>
    /// Labeling System Information of the Label Printer used at print. Maximum length: 255
    /// </summary>
    public string? LabelPrinterLabelingSystemInformation { get; set; }

    /// <summary>
    /// State of the print. Maximum length: 255
    /// </summary>
    public string? State { get; set; }

    /// <summary>
    /// State Details of the print. Maximum length: 255
    /// </summary>
    public string? StateDetails { get; set; }

    /// <summary>
    /// Id of the user that initiated the print.
    /// </summary>
    public string? InitiatedBy { get; set; }

    /// <summary>
    /// Reason for initiating the print. Maximum length: 255
    /// </summary>
    public string? Reason { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by LabelTemplateSourceFile.
    /// </summary>
    public global::Opcenter.Sdk.MasterData.Entitys.Types.Foundation.File? LabelTemplateSourceFile_Id { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by LabelTemplateSourceFile_Id.
    /// </summary>
    public Guid? LabelTemplateSourceFile_Id_Id { get; set; }

    /// <summary>
    /// Timestamp of the moment the print was issued.
    /// </summary>
    public DateTimeOffset Timestamp { get; set; }

    /// <summary>
    /// Id of the Label Template used at print.
    /// </summary>
    public Guid LabelTemplateId { get; set; }

    /// <summary>
    /// Encoding of the Label Template used at print.
    /// </summary>
    public global::Opcenter.Sdk.MasterData.Entitys.Types.LBM_MS.Reading.Encoding LabelTemplateEncoding { get; set; }

    /// <summary>
    /// Id of the Label Type used at print.
    /// </summary>
    public Guid LabelTypeId { get; set; }

    /// <summary>
    /// Id of the Label Printer used at print.
    /// </summary>
    public Guid LabelPrinterId { get; set; }

    /// <summary>
    /// Labeling System type of the Label Printer used at print.
    /// </summary>
    public global::Opcenter.Sdk.MasterData.Entitys.Types.LBM_MS.Reading.LabelingSystemType LabelPrinterLabelingSystem { get; set; }

    /// <summary>
    /// Number of printed copies.
    /// </summary>
    public int NoOfCopies { get; set; }

    /// <summary>
    /// The Opcenter LabelPrintHistoryTags field.
    /// </summary>
    public List<LabelPrintHistoryTag>? LabelPrintHistoryTags { get; set; }
}
