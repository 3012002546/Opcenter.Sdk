namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Creates a copy of an Inspection Operation revision.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class CopyInspectionOperationRevision
    : AppCommandBase<CopyInspectionOperationRevision, CopyInspectionOperationRevision.Request, CopyInspectionOperationRevision.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CopyInspectionOperationRevision(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CopyInspectionOperationRevision.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="sourceNId">
        /// Natural identifier of the source Inspection Operation. Maximum length: 255
        /// </param>
        /// <param name="sourceRevision">
        /// Revision of the source Inspection Operation. Maximum length: 255
        /// </param>
        /// <param name="targetNId">
        /// Natural identifier of the target Inspection Operation. Maximum length: 255
        /// </param>
        /// <param name="targetRevision">
        /// Revision of the target Inspection Operation. Maximum length: 255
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
        /// Natural identifier of the source Inspection Operation. Maximum length: 255
        /// </summary>
        public string SourceNId { get; }

        /// <summary>
        /// Revision of the source Inspection Operation. Maximum length: 255
        /// </summary>
        public string SourceRevision { get; }

        /// <summary>
        /// Natural identifier of the target Inspection Operation. Maximum length: 255
        /// </summary>
        public string TargetNId { get; }

        /// <summary>
        /// Revision of the target Inspection Operation. Maximum length: 255
        /// </summary>
        public string TargetRevision { get; }
    }

    /// <summary>
    /// The result returned by CopyInspectionOperationRevision.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// Identifier of the copied Inspection Operation revision.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
