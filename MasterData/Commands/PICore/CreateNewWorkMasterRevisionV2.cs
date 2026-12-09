namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Creates a new Work Master as revision of an existing Work Master.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class CreateNewWorkMasterRevisionV2
    : AppCommandBase<CreateNewWorkMasterRevisionV2, CreateNewWorkMasterRevisionV2.Request, CreateNewWorkMasterRevisionV2.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateNewWorkMasterRevisionV2(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateNewWorkMasterRevisionV2.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="sourceNId">
        /// The natural identifier of the Work Master you want to create a new revision of. Maximum length:
        /// 255
        /// </param>
        /// <param name="sourceRevision">
        /// The revision of the Work Master. Maximum length: 128.
        /// </param>
        /// <param name="targetRevision">
        /// The new revision of the Work Master. Maximum length: 128.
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
        /// The natural identifier of the Work Master you want to create a new revision of. Maximum length:
        /// 255
        /// </summary>
        public string SourceNId { get; }

        /// <summary>
        /// The revision of the Work Master. Maximum length: 128.
        /// </summary>
        public string SourceRevision { get; }

        /// <summary>
        /// The new revision of the Work Master. Maximum length: 128.
        /// </summary>
        public string TargetRevision { get; }
    }

    /// <summary>
    /// The result returned by CreateNewWorkMasterRevisionV2.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The identifier of the Work Master created as new revision of an existing Work Master.
        /// </summary>
        public Guid? WorkMasterId { get; init; }
    }
}
