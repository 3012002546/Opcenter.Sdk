namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Calls the CopyBillOfQualityRevision public command in the WorkInstruction App.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class CopyBillOfQualityRevision
    : AppCommandBase<CopyBillOfQualityRevision, CopyBillOfQualityRevision.Request, CopyBillOfQualityRevision.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CopyBillOfQualityRevision(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CopyBillOfQualityRevision.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="sourceNId">
        /// The natural identifier of the source Bill Of Quality. Maximum length: 255
        /// </param>
        /// <param name="sourceRevision">
        /// The revision of the source Bill Of Quality. Maximum length: 255
        /// </param>
        /// <param name="targetNId">
        /// Natural identifier of the target Bill Of Quality. Maximum length: 255
        /// </param>
        /// <param name="targetRevision">
        /// Revision of the target Bill Of Quality. Maximum length: 255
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
        /// The natural identifier of the source Bill Of Quality. Maximum length: 255
        /// </summary>
        public string SourceNId { get; }

        /// <summary>
        /// The revision of the source Bill Of Quality. Maximum length: 255
        /// </summary>
        public string SourceRevision { get; }

        /// <summary>
        /// Natural identifier of the target Bill Of Quality. Maximum length: 255
        /// </summary>
        public string TargetNId { get; }

        /// <summary>
        /// Revision of the target Bill Of Quality. Maximum length: 255
        /// </summary>
        public string TargetRevision { get; }
    }

    /// <summary>
    /// The result returned by CopyBillOfQualityRevision.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// Identifier of the copied Bill Of Quality.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
