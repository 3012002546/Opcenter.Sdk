namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Creates an Operation.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class CreateOperation
    : AppCommandBase<CreateOperation, CreateOperation.Request, CreateOperation.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateOperation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateOperation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the Operation. Maximum length: 255
        /// </param>
        /// <param name="revision">
        /// The revision of the Operation. Maximum length: 128.
        /// </param>
        public Request(string nId, string revision)
        {
            ArgumentNullException.ThrowIfNull(nId);
            ArgumentNullException.ThrowIfNull(revision);

            NId = nId;
            Revision = revision;
        }

        /// <summary>
        /// The natural key identifier of the Operation. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The revision of the Operation. Maximum length: 128.
        /// </summary>
        public string Revision { get; }

        /// <summary>
        /// The name assigned to the Operation. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Operation. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The natural key identifier of the State Machine to which the Status of the Operation belongs.
        /// Maximum length: 255
        /// </summary>
        public string? StateMachineNId { get; init; }

        /// <summary>
        /// The natural key identifier of the related Equipment. Maximum length: 255
        /// </summary>
        public string? EquipmentNId { get; init; }
    }

    /// <summary>
    /// The result returned by CreateOperation.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Operation.
        /// </summary>
        public Guid? OperationId { get; init; }
    }
}
