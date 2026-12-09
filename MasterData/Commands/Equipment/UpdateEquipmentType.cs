using Opcenter.Sdk.MasterData.Entitys.Types.EQU_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// Updates one or more properties of an Equipment Type.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class UpdateEquipmentType
    : AppCommandBase<UpdateEquipmentType, UpdateEquipmentType.Request, UpdateEquipmentType.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateEquipmentType(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateEquipmentType.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Equipment Type to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Equipment Type to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The name assigned to the Equipment Type. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Equipment Type. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The natural key identifier of the State Machine to which the Initial Status of the Equipment Type
        /// belongs. Maximum length: 255
        /// </summary>
        public string? StateMachineNId { get; init; }

        /// <summary>
        /// The natural key identifier of the Equipment Configuration Level associated to the Equipment Type.
        /// Maximum length: 255
        /// </summary>
        public string? LevelNId { get; init; }

        /// <summary>
        /// List of Properties to be added to the Equipment Type.
        /// </summary>
        public List<PropertyParameterType>? Properties { get; init; }
    }

    /// <summary>
    /// The result returned by UpdateEquipmentType.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of primary key identifiers of the added Properties.
        /// </summary>
        public List<Guid>? PropertyIds { get; init; }
    }
}
