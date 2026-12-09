namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Creates a new revision of the Inspection Operation.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class CreateInspectionOperationRevision
    : AppCommandBase<CreateInspectionOperationRevision, CreateInspectionOperationRevision.Request, CreateInspectionOperationRevision.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateInspectionOperationRevision(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateInspectionOperationRevision.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="inspectionOperationId">
        /// Identifier of the Inspection Operation.
        /// </param>
        /// <param name="targetRevision">
        /// The new revision to be created for the Inspection Operation. Maximum length: 255
        /// </param>
        public Request(Guid inspectionOperationId, string targetRevision)
        {
            ArgumentNullException.ThrowIfNull(targetRevision);

            InspectionOperationId = inspectionOperationId;
            TargetRevision = targetRevision;
        }

        /// <summary>
        /// Identifier of the Inspection Operation.
        /// </summary>
        public Guid InspectionOperationId { get; }

        /// <summary>
        /// The new revision to be created for the Inspection Operation. Maximum length: 255
        /// </summary>
        public string TargetRevision { get; }
    }

    /// <summary>
    /// The result returned by CreateInspectionOperationRevision.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// Identifier of the revised Inspection Operation.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
