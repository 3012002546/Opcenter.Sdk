namespace Opcenter.Sdk.MasterData.Commands.Task;

/// <summary>
/// Copies a Task Definition revision.
/// </summary>
[OpcenterApp(OpcenterApps.Task)]
public sealed class CopyTaskDefinitionRevision
    : AppCommandBase<CopyTaskDefinitionRevision, CopyTaskDefinitionRevision.Request, CopyTaskDefinitionRevision.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CopyTaskDefinitionRevision(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CopyTaskDefinitionRevision.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="sourceNId">
        /// The natural key identifier of the source Task Definition. Maximum length: 255
        /// </param>
        /// <param name="sourceRevision">
        /// The revision of the source Task Definition. Maximum length: 128.
        /// </param>
        /// <param name="targetNId">
        /// The natural key identifier of the new Task Definition. Maximum length: 255
        /// </param>
        /// <param name="targetRevision">
        /// The revision of the new Task Definition. Maximum length: 128.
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
        /// The natural key identifier of the source Task Definition. Maximum length: 255
        /// </summary>
        public string SourceNId { get; }

        /// <summary>
        /// The revision of the source Task Definition. Maximum length: 128.
        /// </summary>
        public string SourceRevision { get; }

        /// <summary>
        /// The natural key identifier of the new Task Definition. Maximum length: 255
        /// </summary>
        public string TargetNId { get; }

        /// <summary>
        /// The revision of the new Task Definition. Maximum length: 128.
        /// </summary>
        public string TargetRevision { get; }
    }

    /// <summary>
    /// The result returned by CopyTaskDefinitionRevision.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Task Definition.
        /// </summary>
        public Guid? TaskDefinitionId { get; init; }
    }
}
