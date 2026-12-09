namespace Opcenter.Sdk.OperationalData.Commands.WorkInstruction;

/// <summary>
/// Creates an Inspection Value.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class CreateInspectionValuewithES
    : AppCommandBase<CreateInspectionValuewithES, CreateInspectionValuewithES.Request, CreateInspectionValuewithES.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateInspectionValuewithES(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateInspectionValuewithES.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="inspectionAcquisitionContextId">
        /// The Opcenter InspectionAcquisitionContextId input field.
        /// </param>
        public Request(Guid inspectionAcquisitionContextId)
        {
            InspectionAcquisitionContextId = inspectionAcquisitionContextId;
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
        /// The Opcenter MeasuredAttributeValue input field.
        /// </summary>
        public bool? MeasuredAttributeValue { get; init; }

        /// <summary>
        /// The Opcenter MeasuredVariableValue input field.
        /// </summary>
        public decimal? MeasuredVariableValue { get; init; }

        /// <summary>
        /// The Opcenter FailureId input field.
        /// </summary>
        public Guid? FailureId { get; init; }
    }

    /// <summary>
    /// The result returned by CreateInspectionValuewithES.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The Opcenter Id output field.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
