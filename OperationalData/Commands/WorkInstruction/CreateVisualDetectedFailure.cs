namespace Opcenter.Sdk.OperationalData.Commands.WorkInstruction;

/// <summary>
/// Creates a visual detected failure.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class CreateVisualDetectedFailure
    : AppCommandBase<CreateVisualDetectedFailure, CreateVisualDetectedFailure.Request, CreateVisualDetectedFailure.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateVisualDetectedFailure(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateVisualDetectedFailure.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="inspectionAcquisitionContextId">
        /// Identifier of the related Inspection Acquisition Context.
        /// </param>
        /// <param name="failureNId">
        /// Natural identifier of the failures association. Maximum length: 255
        /// </param>
        public Request(Guid inspectionAcquisitionContextId, string failureNId)
        {
            ArgumentNullException.ThrowIfNull(failureNId);

            InspectionAcquisitionContextId = inspectionAcquisitionContextId;
            FailureNId = failureNId;
        }

        /// <summary>
        /// Identifier of the related Inspection Acquisition Context.
        /// </summary>
        public Guid InspectionAcquisitionContextId { get; }

        /// <summary>
        /// Natural Identifier of the related Material Tracking Unit. Maximum length: 255
        /// </summary>
        public string? MTUNId { get; init; }

        /// <summary>
        /// Natural identifier of the failures association. Maximum length: 255
        /// </summary>
        public string FailureNId { get; }

        /// <summary>
        /// Number of measured failures.
        /// </summary>
        public int? Count { get; init; }

        /// <summary>
        /// [Deprecated] The coordinates where the detected failures have been found. Maximum length: Max
        /// </summary>
        public string? Coords { get; init; }
    }

    /// <summary>
    /// The result returned by CreateVisualDetectedFailure.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The identifier of the visual detected failure.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
