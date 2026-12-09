namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// Deletes the selected Equipment Types.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class DeleteEquipmentTypes
    : AppCommandBase<DeleteEquipmentTypes, DeleteEquipmentTypes.Request, DeleteEquipmentTypes.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteEquipmentTypes(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteEquipmentTypes.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="ids">
        /// The Opcenter Ids input field.
        /// </param>
        public Request(List<Guid> ids)
        {
            ArgumentNullException.ThrowIfNull(ids);

            Ids = ids;
        }

        /// <summary>
        /// The Opcenter Ids input field.
        /// </summary>
        public List<Guid> Ids { get; }
    }

    /// <summary>
    /// The result returned by DeleteEquipmentTypes.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The Opcenter DeletedEquipmentTypes output field.
        /// </summary>
        public List<Guid>? DeletedEquipmentTypes { get; init; }

        /// <summary>
        /// The Opcenter NotDeletedEquipmentTypes output field.
        /// </summary>
        public List<Guid>? NotDeletedEquipmentTypes { get; init; }
    }
}
