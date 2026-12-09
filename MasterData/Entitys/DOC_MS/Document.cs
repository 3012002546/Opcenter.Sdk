namespace Opcenter.Sdk.MasterData.Entitys.DOC_MS;

/// <summary>
/// Represents the Document
/// </summary>
[OpcenterApp(OpcenterApps.Document)]
public class Document : Entity<Document>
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
    /// The natural key identifier of the Document. Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Document.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Document.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The MIME type of the Document (i.e.: pdf, gif, ...) Maximum length: 255
    /// </summary>
    public string? MIMEType { get; set; }

    /// <summary>
    /// The file name of the Document. Maximum length: 255
    /// </summary>
    public string? FileName { get; set; }

    /// <summary>
    /// The file name of the Icon. Maximum length: 255
    /// </summary>
    public string? IconName { get; set; }

    /// <summary>
    /// Team Center EWI Document Url Maximum length: Max
    /// </summary>
    public string? Url { get; set; }

    /// <summary>
    /// URLSource
    /// </summary>
    public global::Opcenter.Sdk.MasterData.Entitys.Types.DOC_MS.Reading.UrlSourceEnum? UrlSource { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Icon.
    /// </summary>
    public global::Opcenter.Sdk.MasterData.Entitys.Types.Foundation.File? Icon_Id { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Icon_Id.
    /// </summary>
    public Guid? Icon_Id_Id { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by LocalFile.
    /// </summary>
    public global::Opcenter.Sdk.MasterData.Entitys.Types.Foundation.File? LocalFile_Id { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by LocalFile_Id.
    /// </summary>
    public Guid? LocalFile_Id_Id { get; set; }

    /// <summary>
    /// The repositoty type of the Document. Default: Local
    /// </summary>
    public global::Opcenter.Sdk.MasterData.Entitys.Types.DOC_MS.Reading.DocumentType RepositoryType { get; set; }

    /// <summary>
    /// The Opcenter Category field.
    /// </summary>
    public List<Category>? Category { get; set; }
}
