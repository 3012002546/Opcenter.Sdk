namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// Deletes an Equipment Type Property Attribute.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class DeleteEquipmentTypePropertyAttribute
    : AppCommandBase<DeleteEquipmentTypePropertyAttribute, DeleteEquipmentTypePropertyAttribute.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteEquipmentTypePropertyAttribute(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteEquipmentTypePropertyAttribute.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Equipment Type Property Attribute to be deleted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Equipment Type Property Attribute to be deleted.
        /// </summary>
        public Guid Id { get; }
    }
}
