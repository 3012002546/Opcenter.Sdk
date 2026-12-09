namespace Opcenter.Sdk.MasterData.Commands.Document;

/// <summary>
/// Creates a new DocumentCategory
/// </summary>
[OpcenterApp(OpcenterApps.Document)]
public sealed class CreateDocumentCategory
    : AppCommandBase<CreateDocumentCategory, CreateDocumentCategory.Request, CreateDocumentCategory.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateDocumentCategory(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateDocumentCategory.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the DocumentCategory. Maximum length: 255
        /// </param>
        public Request(string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
        }

        /// <summary>
        /// The natural key identifier of the DocumentCategory. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name assigned to the DocumentCategory. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the DocumentCategory. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }
    }

    /// <summary>
    /// The result returned by CreateDocumentCategory.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// -
        /// </summary>
        public Guid? DocumentCategoryId { get; init; }
    }
}
