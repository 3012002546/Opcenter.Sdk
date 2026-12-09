namespace Opcenter.Sdk.OperationalData.Commands.WorkInstruction;

/// <summary>
/// Creates an Inspection Value.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class CreateInspectionValue
    : AppCommandBase<CreateInspectionValue, CreateInspectionValue.Request, CreateInspectionValue.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateInspectionValue(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateInspectionValue.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="inspectionAcquisitionContextId">
        /// Identifier of the related Inspection Acquisition Context.
        /// </param>
        public Request(Guid inspectionAcquisitionContextId)
        {
            InspectionAcquisitionContextId = inspectionAcquisitionContextId;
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
        /// The measured attribute value.
        /// </summary>
        public bool? MeasuredAttributeValue { get; init; }

        /// <summary>
        /// The measured variable value.
        /// </summary>
        public decimal? MeasuredVariableValue { get; init; }

        /// <summary>
        /// Primary Key Identifier of the failure associated.
        /// </summary>
        public Guid? FailureId { get; init; }
    }

    /// <summary>
    /// The result returned by CreateInspectionValue.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The identifier of the inspection value.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
