namespace Opcenter.Sdk.OperationalData.ReadingFunctions.WorkInstruction;

/// <summary>
/// Calls the GetAcquiredSamplesForInspectionOrderOperation Reading Function in the WorkInstruction App.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class GetAcquiredSamplesForInspectionOrderOperation
    : ReadingFunctionBase<GetAcquiredSamplesForInspectionOrderOperation, GetAcquiredSamplesForInspectionOrderOperation.Request, GetAcquiredSamplesForInspectionOrderOperation.Response>
{
    private GetAcquiredSamplesForInspectionOrderOperation()
    {
    }

    /// <summary>
    /// Input parameters for GetAcquiredSamplesForInspectionOrderOperation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="inspectionOrderOperationId">
        /// -
        /// </param>
        public Request(Guid inspectionOrderOperationId)
        {
            InspectionOrderOperationId = inspectionOrderOperationId;
        }

        /// <summary>
        /// -
        /// </summary>
        public Guid InspectionOrderOperationId { get; }
    }

    /// <summary>
    /// One record returned by GetAcquiredSamplesForInspectionOrderOperation.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// Natural Identifier of the Material Tracking Unit. Maximum length: 255
        /// </summary>
        public string MTUNId { get; init; } = string.Empty;

        /// <summary>
        /// Indicates if the inspected value is related to an Attributive Characteristic.
        /// </summary>
        public bool? MeasuredAttributiveValue { get; init; }

        /// <summary>
        /// Value inspected for the Variable Characteristic.
        /// </summary>
        public decimal? MeasuredVariableValue { get; init; }

        /// <summary>
        /// Natural Identifier of the inspected Visual Characteristic. Maximum length: 255
        /// </summary>
        public string? VisualFailureNId { get; init; }

        /// <summary>
        /// Number of detected Visual defects.
        /// </summary>
        public int? VisualFailureCount { get; init; }

        /// <summary>
        /// User that performed the quality inspection. Maximum length: 255
        /// </summary>
        public string User { get; init; } = string.Empty;

        /// <summary>
        /// Date and time when the quality inspection has been performed.
        /// </summary>
        public DateTimeOffset? Timestamp { get; init; }

        /// <summary>
        /// Natural Identifier of the equipment involved in the quality inspection. Maximum length: 255
        /// </summary>
        public string? EquipmentNId { get; init; }

        /// <summary>
        /// Indicates if a violation occurred with respect to the expected value.
        /// </summary>
        public bool? AnyViolation { get; init; }

        /// <summary>
        /// Natural Identifier of the Characteristic Representation. Maximum length: 255
        /// </summary>
        public string? CharacteristicRepresentationNId { get; init; }

        /// <summary>
        /// Natural Identifier of failure added at runtime. Maximum length: 255
        /// </summary>
        public string? FailureNId { get; init; }
    }
}
