using Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.Sampling;

/// <summary>
/// Updates an existing Sample Definition (Characteristic Representation). A Sample Definition is internally
/// managed as a Characteristic Representation.
/// </summary>
[OpcenterApp(OpcenterApps.Sampling)]
public sealed class UpdateQualityExecutionCharacteristicRepresentation
    : AppCommandBase<UpdateQualityExecutionCharacteristicRepresentation, UpdateQualityExecutionCharacteristicRepresentation.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateQualityExecutionCharacteristicRepresentation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateQualityExecutionCharacteristicRepresentation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="processDefinitionNId">
        /// The natural identifier of the associated Process Definition. Maximum length: 255
        /// </param>
        /// <param name="sampleType">
        /// The type of Sample as recognized by the Laboratory. Maximum length: 255
        /// </param>
        /// <param name="id">
        /// The identifier of the Characteristic Representation.
        /// </param>
        public Request(string processDefinitionNId, string sampleType, Guid id)
        {
            ArgumentNullException.ThrowIfNull(processDefinitionNId);
            ArgumentNullException.ThrowIfNull(sampleType);

            ProcessDefinitionNId = processDefinitionNId;
            SampleType = sampleType;
            Id = id;
        }

        /// <summary>
        /// The name of the Characteristic Representation. Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The Revision of the Characteristic Representation. Maximum length: 255
        /// </summary>
        public string? Revision { get; init; }

        /// <summary>
        /// The natural identifier of the associated Process Definition. Maximum length: 255
        /// </summary>
        public string ProcessDefinitionNId { get; }

        /// <summary>
        /// The Revision of the associated Process Definition. Maximum length: 255
        /// </summary>
        public string? ProcessDefinitionRevision { get; init; }

        /// <summary>
        /// The type of Sample as recognized by the Laboratory. Maximum length: 255
        /// </summary>
        public string SampleType { get; }

        /// <summary>
        /// The quantity of Sample to be inspected.
        /// </summary>
        public QuantityParameterType? SampleQuantity { get; init; }

        /// <summary>
        /// The identifier of the Characteristic Representation.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The number of measurements to be taken for the sample.
        /// </summary>
        public int? SampleSize { get; init; }

        /// <summary>
        /// The primary key of the Characteristic Representation Frequency.
        /// </summary>
        public Guid? CharacteristicRepresentationFrequencyId { get; init; }

        /// <summary>
        /// The interval at which the Inspection will be executed, when the Frequency is selected as Part
        /// Based.
        /// </summary>
        public decimal? CharacteristicRepresentationFrequencyValue { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? TimeBasedScheduleMode { get; init; }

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
}
