namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Makes a copy of an existing revision of a Work Master.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class CopyWorkMasterRevisionV2
    : AppCommandBase<CopyWorkMasterRevisionV2, CopyWorkMasterRevisionV2.Request, CopyWorkMasterRevisionV2.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CopyWorkMasterRevisionV2(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CopyWorkMasterRevisionV2.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="sourceNId">
        /// The natural identifier of the Work Master whose revision has to be copied. Maximum length: 255
        /// </param>
        /// <param name="sourceRevision">
        /// The revision of the Work Master that has to be copied. Maximum length: 128.
        /// </param>
        /// <param name="targetNId">
        /// The natural identifier of the new revision of the Work Master. Maximum length: 255
        /// </param>
        /// <param name="targetRevision">
        /// The revision of the Work Master copy. Maximum length: 255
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
        /// The natural identifier of the Work Master whose revision has to be copied. Maximum length: 255
        /// </summary>
        public string SourceNId { get; }

        /// <summary>
        /// The revision of the Work Master that has to be copied. Maximum length: 128.
        /// </summary>
        public string SourceRevision { get; }

        /// <summary>
        /// The natural identifier of the new revision of the Work Master. Maximum length: 255
        /// </summary>
        public string TargetNId { get; }

        /// <summary>
        /// The revision of the Work Master copy. Maximum length: 255
        /// </summary>
        public string TargetRevision { get; }
    }

    /// <summary>
    /// The result returned by CopyWorkMasterRevisionV2.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The identifier of the new Work Master.
        /// </summary>
        public Guid? WorkMasterId { get; init; }
    }
}
