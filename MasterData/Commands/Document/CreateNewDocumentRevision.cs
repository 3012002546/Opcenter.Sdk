namespace Opcenter.Sdk.MasterData.Commands.Document;

/// <summary>
/// Creates a new Document Revision.
/// </summary>
[OpcenterApp(OpcenterApps.Document)]
public sealed class CreateNewDocumentRevision
    : AppCommandBase<CreateNewDocumentRevision, CreateNewDocumentRevision.Request, CreateNewDocumentRevision.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateNewDocumentRevision(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateNewDocumentRevision.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="sourceNId">
        /// The natural key identifier of the source Document. Maximum length: 255
        /// </param>
        /// <param name="sourceRevision">
        /// The revision of the source Document. Maximum length: 128.
        /// </param>
        /// <param name="targetRevision">
        /// The revision of the new Document. Maximum length: 128.
        /// </param>
        public Request(string sourceNId, string sourceRevision, string targetRevision)
        {
            ArgumentNullException.ThrowIfNull(sourceNId);
            ArgumentNullException.ThrowIfNull(sourceRevision);
            ArgumentNullException.ThrowIfNull(targetRevision);

            SourceNId = sourceNId;
            SourceRevision = sourceRevision;
            TargetRevision = targetRevision;
        }

        /// <summary>
        /// The natural key identifier of the source Document. Maximum length: 255
        /// </summary>
        public string SourceNId { get; }

        /// <summary>
        /// The revision of the source Document. Maximum length: 128.
        /// </summary>
        public string SourceRevision { get; }

        /// <summary>
        /// The revision of the new Document. Maximum length: 128.
        /// </summary>
        public string TargetRevision { get; }
    }

    /// <summary>
    /// The result returned by CreateNewDocumentRevision.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Document revision.
        /// </summary>
        public Guid? NewDocumentRevisionId { get; init; }
    }
}
