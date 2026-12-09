namespace Opcenter.Sdk.MasterData.Commands.Defect;

/// <summary>
/// Create an attachment storing the uploaded file
/// </summary>
[OpcenterApp(OpcenterApps.Defect)]
public sealed class CreateAttachment
    : AppCommandBase<CreateAttachment, CreateAttachment.Request, CreateAttachment.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateAttachment(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateAttachment.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the Attachment Maximum length: 255
        /// </param>
        /// <param name="file">
        /// The file attachment
        /// </param>
        public Request(string nId, global::Opcenter.Sdk.MasterData.Entitys.Types.DEF_MS.Contracts.FileType @file)
        {
            ArgumentNullException.ThrowIfNull(nId);
            ArgumentNullException.ThrowIfNull(@file);

            NId = nId;
            File = @file;
        }

        /// <summary>
        /// The natural key identifier of the Attachment Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name assigned to the Attachment Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Attachment Maximum length: 255
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The file attachment
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.DEF_MS.Contracts.FileType File { get; }

        /// <summary>
        /// the ico file associated with the attachement
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.DEF_MS.Contracts.FileType? Icon { get; init; }
    }

    /// <summary>
    /// The result returned by CreateAttachment.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Attachment
        /// </summary>
        public Guid? Id { get; init; }
    }
}
