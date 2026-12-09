namespace Opcenter.Sdk.MasterData.Commands.Defect;

/// <summary>
/// Creates a new Failure Revision.
/// </summary>
[OpcenterApp(OpcenterApps.Defect)]
public sealed class CreateNewFailureRevision
    : AppCommandBase<CreateNewFailureRevision, CreateNewFailureRevision.Request, CreateNewFailureRevision.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateNewFailureRevision(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateNewFailureRevision.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="sourceNId">
        /// The natural key identifier of the Failure to copy Maximum length: 255
        /// </param>
        /// <param name="sourceRevision">
        /// The revision of the Failure to copy Maximum length: 128.
        /// </param>
        /// <param name="targetRevision">
        /// Revision of the new failure Maximum length: 128.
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
        /// The natural key identifier of the Failure to copy Maximum length: 255
        /// </summary>
        public string SourceNId { get; }

        /// <summary>
        /// The revision of the Failure to copy Maximum length: 128.
        /// </summary>
        public string SourceRevision { get; }

        /// <summary>
        /// Revision of the new failure Maximum length: 128.
        /// </summary>
        public string TargetRevision { get; }
    }

    /// <summary>
    /// The result returned by CreateNewFailureRevision.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Failure
        /// </summary>
        public Guid? Id { get; init; }
    }
}
