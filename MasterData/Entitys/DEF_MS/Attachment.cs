namespace Opcenter.Sdk.MasterData.Entitys.DEF_MS;

/// <summary>
/// Defines an attachment
/// </summary>
[OpcenterApp(OpcenterApps.Defect)]
public class Attachment : Entity<Attachment>
{
    /// <summary>
    /// The primary key identifier of the Attachment Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public List<Failure>? Failures { get; set; }

    /// <summary>
    /// The name assigned to the Attachment.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Attachment.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by FileAttachment.
    /// </summary>
    public global::Opcenter.Sdk.MasterData.Entitys.Types.Foundation.File? FileAttachment_Id { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by FileAttachment_Id.
    /// </summary>
    public Guid? FileAttachment_Id_Id { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by IconAttachment.
    /// </summary>
    public global::Opcenter.Sdk.MasterData.Entitys.Types.Foundation.File? IconAttachment_Id { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by IconAttachment_Id.
    /// </summary>
    public Guid? IconAttachment_Id_Id { get; set; }
}
