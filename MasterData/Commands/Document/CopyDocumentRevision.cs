namespace Opcenter.Sdk.MasterData.Commands.Document;

/// <summary>
/// Copies a Document revision.
/// </summary>
[OpcenterApp(OpcenterApps.Document)]
public sealed class CopyDocumentRevision
    : AppCommandBase<CopyDocumentRevision, CopyDocumentRevision.Request, CopyDocumentRevision.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CopyDocumentRevision(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CopyDocumentRevision.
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
        /// <param name="targetNId">
        /// The natural key identifier of the new Document. Maximum length: 255
        /// </param>
        /// <param name="targetRevision">
        /// The revision of the new Document. Maximum length: 128.
        /// </param>
        public Request(string sourceNId, string sourceRevision, string targetNId, string targetRevision)
        {
            ArgumentNullException.ThrowIfNull(sourceNId);
            ArgumentNullException.ThrowIfNull(sourceRevision);
            ArgumentNullException.ThrowIfNull(targetNId);
            ArgumentNullException.ThrowIfNull(targetRevision);

            SourceNId = sourceNId;
            SourceRevision = sourceRevision;
            TargetNId = targetNId;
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
        /// The natural key identifier of the new Document. Maximum length: 255
        /// </summary>
        public string TargetNId { get; }

        /// <summary>
        /// The revision of the new Document. Maximum length: 128.
        /// </summary>
        public string TargetRevision { get; }
    }

    /// <summary>
    /// The result returned by CopyDocumentRevision.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Document revision.
        /// </summary>
        public Guid? DocumentId { get; init; }
    }
}
