namespace Opcenter.Sdk.OperationalData.Commands.Sampling;

/// <summary>
/// This command calls the StartWorkProcessExtended command (from PICore_OP) to create and execute a new Work
/// Process that involves a Sample Definition / Inspection Defintion.
/// </summary>
[OpcenterApp(OpcenterApps.Sampling)]
public sealed class StartSampleDefinitionWorkProcess
    : AppCommandBase<StartSampleDefinitionWorkProcess, StartSampleDefinitionWorkProcess.Request, StartSampleDefinitionWorkProcess.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public StartSampleDefinitionWorkProcess(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for StartSampleDefinitionWorkProcess.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="materialNId">
        /// The natural identifier of the Material. Maximum length: 255
        /// </param>
        /// <param name="materialRevision">
        /// The Revision of the Material. Maximum length: 255
        /// </param>
        /// <param name="characteristicRepresentationNId">
        /// The natural identifier of the Characteristic Representation. Maximum length: 255
        /// </param>
        /// <param name="characteristicRepresentationRevision">
        /// The Revision of the Characteristic Representation. Maximum length: 255
        /// </param>
        public Request(
            string materialNId,
            string materialRevision,
            string characteristicRepresentationNId,
            string characteristicRepresentationRevision)
        {
            ArgumentNullException.ThrowIfNull(materialNId);
            ArgumentNullException.ThrowIfNull(materialRevision);
            ArgumentNullException.ThrowIfNull(characteristicRepresentationNId);
            ArgumentNullException.ThrowIfNull(characteristicRepresentationRevision);

            MaterialNId = materialNId;
            MaterialRevision = materialRevision;
            CharacteristicRepresentationNId = characteristicRepresentationNId;
            CharacteristicRepresentationRevision = characteristicRepresentationRevision;
        }

        /// <summary>
        /// The natural identifier of the Material. Maximum length: 255
        /// </summary>
        public string MaterialNId { get; }

        /// <summary>
        /// The Revision of the Material. Maximum length: 255
        /// </summary>
        public string MaterialRevision { get; }

        /// <summary>
        /// The natural identifier of the Characteristic Representation. Maximum length: 255
        /// </summary>
        public string CharacteristicRepresentationNId { get; }

        /// <summary>
        /// The Revision of the Characteristic Representation. Maximum length: 255
        /// </summary>
        public string CharacteristicRepresentationRevision { get; }

        /// <summary>
        /// The identifier of the related Operation. Maximum length: 255
        /// </summary>
        public string? ReferencedOperation { get; init; }

        /// <summary>
        /// The identifier of the related Work Order. Maximum length: 255
        /// </summary>
        public string? ReferencedWorkOrder { get; init; }

        /// <summary>
        /// The identifier of the related Inspection Order if any. Maximum length: 255
        /// </summary>
        public string? InspectionOrder { get; init; }

        /// <summary>
        /// The identifier of the related Inspection Order Operation if any. Maximum length: 255
        /// </summary>
        public string? InspectionOrderOperation { get; init; }

        /// <summary>
        /// The identifier of the Equipment if any. Maximum length: 255
        /// </summary>
        public string? EquipmentNId { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public Guid? TriggeredCommandChainId { get; init; }
    }

    /// <summary>
    /// The result returned by StartSampleDefinitionWorkProcess.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The identifier of Work Process.
        /// </summary>
        public Guid? WorkProcessId { get; init; }

        /// <summary>
        /// The natural identifier of Work Process. Maximum length: 255
        /// </summary>
        public string? WorkProcessNId { get; init; }
    }
}
