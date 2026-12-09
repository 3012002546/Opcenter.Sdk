namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Creates a new revision of the Bill Of Quality.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class CreateBillOfQualityRevision
    : AppCommandBase<CreateBillOfQualityRevision, CreateBillOfQualityRevision.Request, CreateBillOfQualityRevision.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateBillOfQualityRevision(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateBillOfQualityRevision.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="billOfQualityId">
        /// Identifier of the Bill Of Quality.
        /// </param>
        /// <param name="targetRevision">
        /// The new revision to be created for the Bill Of Quality. Maximum length: 255
        /// </param>
        public Request(Guid billOfQualityId, string targetRevision)
        {
            ArgumentNullException.ThrowIfNull(targetRevision);

            BillOfQualityId = billOfQualityId;
            TargetRevision = targetRevision;
        }

        /// <summary>
        /// Identifier of the Bill Of Quality.
        /// </summary>
        public Guid BillOfQualityId { get; }

        /// <summary>
        /// The new revision to be created for the Bill Of Quality. Maximum length: 255
        /// </summary>
        public string TargetRevision { get; }
    }

    /// <summary>
    /// The result returned by CreateBillOfQualityRevision.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// Identifier of the Bill Of Quality revision.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
