using Opcenter.Sdk.OperationalData.Entitys.Types.CHR_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.WorkInstruction;

/// <summary>
/// Creates a Runtime Characteristic Representation Container with its Runtime Characteristic Representations
/// entities.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class CreateRuntimeChrReprContainer
    : AppCommandBase<CreateRuntimeChrReprContainer, CreateRuntimeChrReprContainer.Request, CreateRuntimeChrReprContainer.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateRuntimeChrReprContainer(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateRuntimeChrReprContainer.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// Natural identifier of the Runtime Characteristic Representation Container. Maximum length: 255
        /// </param>
        /// <param name="characteristicRepresentationsInfo">
        /// A navigation property to access the related entity.
        /// </param>
        public Request(
            string nId,
            List<Opcenter.Sdk.OperationalData.Entitys.Types.CHR_OP.Contracts.CharacteristicRepresentationInfo> characteristicRepresentationsInfo)
        {
            ArgumentNullException.ThrowIfNull(nId);
            ArgumentNullException.ThrowIfNull(characteristicRepresentationsInfo);

            NId = nId;
            CharacteristicRepresentationsInfo = characteristicRepresentationsInfo;
        }

        /// <summary>
        /// Natural identifier of the Runtime Characteristic Representation Container. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// A navigation property to access the related entity.
        /// </summary>
        public List<CharacteristicRepresentationInfo> CharacteristicRepresentationsInfo { get; }
    }

    /// <summary>
    /// The result returned by CreateRuntimeChrReprContainer.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// Identifier of the Runtime Characteristic Representation Container.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
