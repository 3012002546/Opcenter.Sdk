namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Creates a new Characteristic Representation.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class CreateCharacteristicRepresentation
    : AppCommandBase<CreateCharacteristicRepresentation, CreateCharacteristicRepresentation.Request, CreateCharacteristicRepresentation.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateCharacteristicRepresentation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateCharacteristicRepresentation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The Natural Identifier of the Characteristic Representation. Maximum length: 255
        /// </param>
        /// <param name="characteristicSpecificationId">
        /// Identifier of the Characteristic Specification the Representation is linked to.
        /// </param>
        /// <param name="sampleSize">
        /// The number of measurements to be taken for the sample.
        /// </param>
        /// <param name="canBeSkipped">
        /// If true measurements can be skipped.
        /// </param>
        /// <param name="characteristicRepresentationFrequencyId">
        /// The primary key of the Characteristic Representation Frequency.
        /// </param>
        public Request(
            string nId,
            Guid characteristicSpecificationId,
            int sampleSize,
            bool canBeSkipped,
            Guid characteristicRepresentationFrequencyId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
            CharacteristicSpecificationId = characteristicSpecificationId;
            SampleSize = sampleSize;
            CanBeSkipped = canBeSkipped;
            CharacteristicRepresentationFrequencyId = characteristicRepresentationFrequencyId;
        }

        /// <summary>
        /// The Natural Identifier of the Characteristic Representation. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name of the Characteristic Representation. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Identifier of the Characteristic Specification the Representation is linked to.
        /// </summary>
        public Guid CharacteristicSpecificationId { get; }

        /// <summary>
        /// The number of measurements to be taken for the sample.
        /// </summary>
        public int SampleSize { get; }

        /// <summary>
        /// If true measurements can be skipped.
        /// </summary>
        public bool CanBeSkipped { get; }

        /// <summary>
        /// The natural key identifier of the Electronic Signature Scenario. Maximum length: 255
        /// </summary>
        public string? ScenarioNId { get; init; }

        /// <summary>
        /// Revision of the Characteristic Representation Maximum length: 255
        /// </summary>
        public string? Revision { get; init; }

        /// <summary>
        /// The primary key of the Characteristic Representation Frequency.
        /// </summary>
        public Guid CharacteristicRepresentationFrequencyId { get; }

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

    /// <summary>
    /// The result returned by CreateCharacteristicRepresentation.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// Identifier of the Characteristic Representation.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
