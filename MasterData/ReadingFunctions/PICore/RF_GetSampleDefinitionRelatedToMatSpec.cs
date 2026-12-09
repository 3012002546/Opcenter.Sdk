namespace Opcenter.Sdk.MasterData.ReadingFunctions.PICore;

/// <summary>
/// Fetches the Sample Definitions that can be associated with the Material Specification.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class RF_GetSampleDefinitionRelatedToMatSpec
    : ReadingFunctionBase<RF_GetSampleDefinitionRelatedToMatSpec, RF_GetSampleDefinitionRelatedToMatSpec.Request, RF_GetSampleDefinitionRelatedToMatSpec.Response>
{
    private RF_GetSampleDefinitionRelatedToMatSpec()
    {
    }

    /// <summary>
    /// Input parameters for RF_GetSampleDefinitionRelatedToMatSpec.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="materialSpecificationId">
        /// The identifier of the Material Specification.
        /// </param>
        /// <param name="workMasterOperationId">
        /// The identifier of the Work Master Operation.
        /// </param>
        public Request(Guid materialSpecificationId, Guid workMasterOperationId)
        {
            MaterialSpecificationId = materialSpecificationId;
            WorkMasterOperationId = workMasterOperationId;
        }

        /// <summary>
        /// The identifier of the Material Specification.
        /// </summary>
        public Guid MaterialSpecificationId { get; }

        /// <summary>
        /// The identifier of the Work Master Operation.
        /// </summary>
        public Guid WorkMasterOperationId { get; }
    }

    /// <summary>
    /// One record returned by RF_GetSampleDefinitionRelatedToMatSpec.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The name of the Sample Definition. Maximum length: 255
        /// </summary>
        public string? SampleDefinitionName { get; init; }

        /// <summary>
        /// The NId of the Sample Definition. Maximum length: 255
        /// </summary>
        public string? SampleDefinitionNId { get; init; }

        /// <summary>
        /// The natural identifier of the quality execution to be performed, such as Part Based or Time Based.
        /// Maximum length: 255
        /// </summary>
        public string? CharacteristicRepresentationFrequencyNId { get; init; }

        /// <summary>
        /// The Revision of the Sample Definition. Maximum length: 255
        /// </summary>
        public string? SampleDefinitionRevision { get; init; }

        /// <summary>
        /// The Current revision of Sample Definition
        /// </summary>
        public bool? SampleDefinitionIsCurrent { get; init; }

        /// <summary>
        /// The type of Sample recognized by the Laboratory. Maximum length: 255
        /// </summary>
        public string? SampleType { get; init; }

        /// <summary>
        /// The frequency type for Time Based quality execution. It can be either Minute or Hourly or Daily.
        /// Maximum length: 255
        /// </summary>
        public string? TimeBasedScheduleMode { get; init; }

        /// <summary>
        /// The value of frequency for performing quality execution.
        /// </summary>
        public decimal? CharacteristicRepresentationFrequencyValue { get; init; }
    }
}
