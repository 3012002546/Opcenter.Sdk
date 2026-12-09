namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Updates an existing Characteristic Failure Association.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class UpdateCharacteristicRepresentation
    : AppCommandBase<UpdateCharacteristicRepresentation, UpdateCharacteristicRepresentation.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateCharacteristicRepresentation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateCharacteristicRepresentation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// Id of the Characteristic Representation.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// Name of the Characteristic Representation. Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Description of the Characteristic Representation. Maximum length: 255
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// Id of the Characteristic Representation.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The number of measurements to be taken for the sample.
        /// </summary>
        public int? SampleSize { get; init; }

        /// <summary>
        /// If true measurements can be skipped.
        /// </summary>
        public bool? CanBeSkipped { get; init; }

        /// <summary>
        /// Identifier of the Characteristic Specification the Representation is linked to.
        /// </summary>
        public Guid? CharacteristicSpecificationId { get; init; }

        /// <summary>
        /// The natural key identifier of the Electronic Signature Scenario. Maximum length: 255
        /// </summary>
        public string? ScenarioNId { get; init; }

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
        /// The Inspection will be executed with selected time based mode. Maximum length: 255
        /// </summary>
        public string? TimeBasedScheduleMode { get; init; }

        /// <summary>
        /// The countdown timer which indicates that after this value the timer will expire.
        /// </summary>
        public int? TimeBasedMandatoryInspectionWarningValue { get; init; }

        /// <summary>
        /// The Unit of Measure for the Mandatory Inspection Warning. It can be minute, hour or day.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.CHR_MS.Contracts.TimeBasedUoM? TimeBasedMandatoryInspectionWarningUoMNId { get; init; }
    }
}
