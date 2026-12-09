namespace Opcenter.Sdk.OperationalData.Commands.WorkInstruction;

/// <summary>
/// Creates a visual detected failure.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class CreateVisualDetectedFailurewithES
    : AppCommandBase<CreateVisualDetectedFailurewithES, CreateVisualDetectedFailurewithES.Request, CreateVisualDetectedFailurewithES.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateVisualDetectedFailurewithES(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateVisualDetectedFailurewithES.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="inspectionAcquisitionContextId">
        /// The Opcenter InspectionAcquisitionContextId input field.
        /// </param>
        /// <param name="failureNId">
        /// The Opcenter FailureNId input field. Maximum length: 255.
        /// </param>
        public Request(Guid inspectionAcquisitionContextId, string failureNId)
        {
            ArgumentNullException.ThrowIfNull(failureNId);

            InspectionAcquisitionContextId = inspectionAcquisitionContextId;
            FailureNId = failureNId;
        }

        /// <summary>
        /// The Opcenter InspectionAcquisitionContextId input field.
        /// </summary>
        public Guid InspectionAcquisitionContextId { get; }

        /// <summary>
        /// The Opcenter MTUNId input field. Maximum length: 255.
        /// </summary>
        public string? MTUNId { get; init; }

        /// <summary>
        /// The Opcenter FailureNId input field. Maximum length: 255.
        /// </summary>
        public string FailureNId { get; }

        /// <summary>
        /// The Opcenter Count input field.
        /// </summary>
        public int? Count { get; init; }

        /// <summary>
        /// The Opcenter Coords input field. Maximum length: 255.
        /// </summary>
        public string? Coords { get; init; }
    }

    /// <summary>
    /// The result returned by CreateVisualDetectedFailurewithES.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The Opcenter Id output field.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
