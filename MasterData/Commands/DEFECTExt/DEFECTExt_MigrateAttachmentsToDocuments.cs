namespace Opcenter.Sdk.MasterData.Commands.DEFECTExt;

/// <summary>
/// It migrates all the Attachment entity instances to the Document entity.
/// </summary>
[OpcenterApp(OpcenterApps.DEFECTExt)]
public sealed class DEFECTExt_MigrateAttachmentsToDocuments
    : AppCommandBase<DEFECTExt_MigrateAttachmentsToDocuments, DEFECTExt_MigrateAttachmentsToDocuments.Request, DEFECTExt_MigrateAttachmentsToDocuments.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DEFECTExt_MigrateAttachmentsToDocuments(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DEFECTExt_MigrateAttachmentsToDocuments.
    /// </summary>
    public sealed class Request
    {
    }

    /// <summary>
    /// The result returned by DEFECTExt_MigrateAttachmentsToDocuments.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The Opcenter NotMigratedAttachmentNIds output field.
        /// </summary>
        public List<string>? NotMigratedAttachmentNIds { get; init; }
    }
}
