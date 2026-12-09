using Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.Sampling;

/// <summary>
/// Creates a new Sample Definition (Characteristic Representation). A Sample Definition is internally managed
/// as a Characteristic Representation.
/// </summary>
[OpcenterApp(OpcenterApps.Sampling)]
public sealed class CreateQualityExecutionCharacteristicRepresentation
    : AppCommandBase<CreateQualityExecutionCharacteristicRepresentation, CreateQualityExecutionCharacteristicRepresentation.Request, CreateQualityExecutionCharacteristicRepresentation.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateQualityExecutionCharacteristicRepresentation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateQualityExecutionCharacteristicRepresentation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural identifier of the Characteristic Representation. Maximum length: 255
        /// </param>
        /// <param name="revision">
        /// The Revision of the Characteristic Representation. Maximum length: 255
        /// </param>
        /// <param name="processDefinitionNId">
        /// The natural identifier of the associated Process Definition. Maximum length: 255
        /// </param>
        /// <param name="sampleType">
        /// The type of Sample recognized by the Laboratory. Maximum length: 255
        /// </param>
        /// <param name="characteristicRepresentationFrequencyId">
        /// The primary key of the Characteristic Representation frequency.
        /// </param>
        public Request(
            string nId,
            string revision,
            string processDefinitionNId,
            string sampleType,
            Guid characteristicRepresentationFrequencyId)
        {
            ArgumentNullException.ThrowIfNull(nId);
            ArgumentNullException.ThrowIfNull(revision);
            ArgumentNullException.ThrowIfNull(processDefinitionNId);
            ArgumentNullException.ThrowIfNull(sampleType);

            NId = nId;
            Revision = revision;
            ProcessDefinitionNId = processDefinitionNId;
            SampleType = sampleType;
            CharacteristicRepresentationFrequencyId = characteristicRepresentationFrequencyId;
        }

        /// <summary>
        /// The natural identifier of the Characteristic Representation. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The Revision of the Characteristic Representation. Maximum length: 255
        /// </summary>
        public string Revision { get; }

        /// <summary>
        /// The natural identifier of the associated Process Definition. Maximum length: 255
        /// </summary>
        public string ProcessDefinitionNId { get; }

        /// <summary>
        /// The Revision of the associated Process Definition. Maximum length: 255
        /// </summary>
        public string? ProcessDefinitionRevision { get; init; }

        /// <summary>
        /// The type of Sample recognized by the Laboratory. Maximum length: 255
        /// </summary>
        public string SampleType { get; }

        /// <summary>
        /// The quantity of Sample to be inspected.
        /// </summary>
        public QuantityParameterType? SampleQuantity { get; init; }

        /// <summary>
        /// The name of the Characteristic Representation. Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The number of measurements to be taken for the sample.
        /// </summary>
        public int? SampleSize { get; init; }

        /// <summary>
        /// The primary key of the Characteristic Representation frequency.
        /// </summary>
        public Guid CharacteristicRepresentationFrequencyId { get; }

        /// <summary>
        /// The interval at which the inspection will be executed, when the Frequency is selected as Part
        /// Based.
        /// </summary>
        public decimal? CharacteristicRepresentationFrequencyValue { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? TimeBasedScheduleMode { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? ScenarioNId { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public Guid? CharacteristicSpecificationId { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public bool? CanBeSkipped { get; init; }
    }

    /// <summary>
    /// The result returned by CreateQualityExecutionCharacteristicRepresentation.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// -
        /// </summary>
        public Guid? Id { get; init; }
    }
}
