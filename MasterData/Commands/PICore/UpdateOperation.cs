namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Updates an Operation.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class UpdateOperation
    : AppCommandBase<UpdateOperation, UpdateOperation.Request, UpdateOperation.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateOperation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateOperation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Operation to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Operation to be updated.
        /// </summary>
        public Guid Id { get; }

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
        /// List of the Operation User Fields to be added.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_MS.Contracts.UserFieldParameterType>? OperationUserFields { get; init; }

        /// <summary>
        /// The natural key identifier of the related Equipment. Maximum length: 255
        /// </summary>
        public string? EquipmentNId { get; init; }
    }

    /// <summary>
    /// The result returned by UpdateOperation.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of the primary key identifiers of the added Operation User Fields.
        /// </summary>
        public List<Guid>? OperationUserFieldIds { get; init; }
    }
}
