namespace Opcenter.Sdk.OperationalData.ReadingFunctions.WorkInstruction;

/// <summary>
/// List the Inspection Definitions associated with an Inpsection Order Operation
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class GetInspectionDefinitionsForInspectionOrderOperation
    : ReadingFunctionBase<GetInspectionDefinitionsForInspectionOrderOperation, GetInspectionDefinitionsForInspectionOrderOperation.Request, GetInspectionDefinitionsForInspectionOrderOperation.Response>
{
    private GetInspectionDefinitionsForInspectionOrderOperation()
    {
    }

    /// <summary>
    /// Input parameters for GetInspectionDefinitionsForInspectionOrderOperation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="inspectionOrderOperationId">
        /// Natural Identifier for Inspection Order Operation.
        /// </param>
        public Request(Guid inspectionOrderOperationId)
        {
            InspectionOrderOperationId = inspectionOrderOperationId;
        }

        /// <summary>
        /// Natural Identifier for Inspection Order Operation.
        /// </summary>
        public Guid InspectionOrderOperationId { get; }
    }

    /// <summary>
    /// One record returned by GetInspectionDefinitionsForInspectionOrderOperation.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? NId { get; init; }

        /// <summary>
        /// - Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public int? SampleSize { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public bool? CanBeSkipped { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? CharacteristicRepresentationFrequencyNId { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public decimal? CharacteristicRepresentationFrequencyValue { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? TimeBasedScheduleMode { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public int? TimeBasedMandatoryInspectionWarningValue { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.CHR_MS.Contracts.TimeBasedUoM? TimeBasedMandatoryInspectionWarningUoM { get; init; }
    }
}
