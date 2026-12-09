namespace Opcenter.Sdk.MasterData.Commands.Document;

/// <summary>
/// Updates a Document.
/// </summary>
[OpcenterApp(OpcenterApps.Document)]
public sealed class UpdateDocument
    : AppCommandBase<UpdateDocument, UpdateDocument.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateDocument(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateDocument.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Document to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Document to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The name assigned to the Document. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Document. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// TCEWIUrl Maximum length: Max
        /// </summary>
        public string? Url { get; init; }
    }
}
