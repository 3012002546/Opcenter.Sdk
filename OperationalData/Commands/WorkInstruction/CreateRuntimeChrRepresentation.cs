using Opcenter.Sdk.OperationalData.Entitys.Types.CHR_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.WorkInstruction;

/// <summary>
/// Add Runtime Characteristic Representations entities to an existing Runtime Characteristic Representation
/// Container.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class CreateRuntimeChrRepresentation
    : AppCommandBase<CreateRuntimeChrRepresentation, CreateRuntimeChrRepresentation.Request, CreateRuntimeChrRepresentation.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateRuntimeChrRepresentation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateRuntimeChrRepresentation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// Identifier of the Runtime Characteristic Representation Container.
        /// </param>
        /// <param name="characteristicRepresentationsInfo">
        /// List of primary key identifiers of the Runtime Characteristic Representations to add to Runtime
        /// Characteristic Representation container.
        /// </param>
        public Request(
            Guid id,
            List<Opcenter.Sdk.OperationalData.Entitys.Types.CHR_OP.Contracts.CharacteristicRepresentationInfo> characteristicRepresentationsInfo)
        {
            ArgumentNullException.ThrowIfNull(characteristicRepresentationsInfo);

            Id = id;
            CharacteristicRepresentationsInfo = characteristicRepresentationsInfo;
        }

        /// <summary>
        /// Identifier of the Runtime Characteristic Representation Container.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// List of primary key identifiers of the Runtime Characteristic Representations to add to Runtime
        /// Characteristic Representation container.
        /// </summary>
        public List<CharacteristicRepresentationInfo> CharacteristicRepresentationsInfo { get; }
    }

    /// <summary>
    /// The result returned by CreateRuntimeChrRepresentation.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// Identifier of the Runtime Characteristic Representation Container.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
