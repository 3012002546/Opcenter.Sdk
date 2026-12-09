namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// Deletes an Equipment Configuration Property Attribute.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class DeleteEquipmentConfigurationPropertyAttribute
    : AppCommandBase<DeleteEquipmentConfigurationPropertyAttribute, DeleteEquipmentConfigurationPropertyAttribute.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteEquipmentConfigurationPropertyAttribute(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteEquipmentConfigurationPropertyAttribute.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Equipment Configuration Property Attribute to be deleted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Equipment Configuration Property Attribute to be deleted.
        /// </summary>
        public Guid Id { get; }
    }
}
