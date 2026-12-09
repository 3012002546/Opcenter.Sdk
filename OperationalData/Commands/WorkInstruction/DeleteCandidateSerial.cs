using Opcenter.Sdk.OperationalData.Entitys.Types.CHR_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.WorkInstruction;

/// <summary>
/// Deletes the Candidate Serial.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class DeleteCandidateSerial
    : AppCommandBase<DeleteCandidateSerial, DeleteCandidateSerial.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteCandidateSerial(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteCandidateSerial.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="materialNId">
        /// The natural identifier of the related Material. Maximum length: 255
        /// </param>
        /// <param name="materialRevision">
        /// The revision of the related Material. Maximum length: 255
        /// </param>
        /// <param name="referencedOperation">
        /// The identifier of the related Operation. Maximum length: 255
        /// </param>
        /// <param name="characteristicRepresentationNId">
        /// The natural identifier of the related Characteristic Representation. Maximum length: 255
        /// </param>
        /// <param name="characteristicRepresentationRevision">
        /// The revision of the related Characteristic Representation. Maximum length: 255
        /// </param>
        /// <param name="candidateSerialInfo">
        /// The list of Containers and their related Serials.
        /// </param>
        public Request(
            string materialNId,
            string materialRevision,
            string referencedOperation,
            string characteristicRepresentationNId,
            string characteristicRepresentationRevision,
            List<Opcenter.Sdk.OperationalData.Entitys.Types.CHR_OP.Contracts.CandidateSerialInfo> candidateSerialInfo)
        {
            ArgumentNullException.ThrowIfNull(materialNId);
            ArgumentNullException.ThrowIfNull(materialRevision);
            ArgumentNullException.ThrowIfNull(referencedOperation);
            ArgumentNullException.ThrowIfNull(characteristicRepresentationNId);
            ArgumentNullException.ThrowIfNull(characteristicRepresentationRevision);
            ArgumentNullException.ThrowIfNull(candidateSerialInfo);

            MaterialNId = materialNId;
            MaterialRevision = materialRevision;
            ReferencedOperation = referencedOperation;
            CharacteristicRepresentationNId = characteristicRepresentationNId;
            CharacteristicRepresentationRevision = characteristicRepresentationRevision;
            CandidateSerialInfo = candidateSerialInfo;
        }

        /// <summary>
        /// The natural identifier of the related Material. Maximum length: 255
        /// </summary>
        public string MaterialNId { get; }

        /// <summary>
        /// The revision of the related Material. Maximum length: 255
        /// </summary>
        public string MaterialRevision { get; }

        /// <summary>
        /// The identifier of the related Operation. Maximum length: 255
        /// </summary>
        public string ReferencedOperation { get; }

        /// <summary>
        /// The natural identifier of the related Characteristic Representation. Maximum length: 255
        /// </summary>
        public string CharacteristicRepresentationNId { get; }

        /// <summary>
        /// The revision of the related Characteristic Representation. Maximum length: 255
        /// </summary>
        public string CharacteristicRepresentationRevision { get; }

        /// <summary>
        /// The list of Containers and their related Serials.
        /// </summary>
        public List<CandidateSerialInfo> CandidateSerialInfo { get; }
    }
}
