namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// Creates an Equipment Type.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class CreateEquipmentType
    : AppCommandBase<CreateEquipmentType, CreateEquipmentType.Request, CreateEquipmentType.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateEquipmentType(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateEquipmentType.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the Equipment Type. Maximum length: 255
        /// </param>
        public Request(string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
        }

        /// <summary>
        /// The natural key identifier of the Equipment Type. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name assigned to the Equipment Type. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Equipment Type. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The natural key identifier of the State Machine, on which the Initial Status, assigned to the
        /// Equipment, created by the Equipment Configuration, is based. Maximum length: 255
        /// </summary>
        public string? StateMachineNId { get; init; }

        /// <summary>
        /// The list of natural key identifier of the State Machines.
        /// </summary>
        public List<string>? StateMachineNIds { get; init; }

        /// <summary>
        /// The natural key identifier of the Equipment Configuration Level associated to the Equipment Type.
        /// Maximum length: 255
        /// </summary>
        public string? LevelNId { get; init; }
    }

    /// <summary>
    /// The result returned by CreateEquipmentType.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Equipment Type.
        /// </summary>
        public Guid? EquipmentTypeId { get; init; }
    }
}
