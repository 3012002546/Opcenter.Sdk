namespace Opcenter.Sdk.OperationalData.Commands.Equipment;

/// <summary>
/// Deletes the Equipment Configuration indentified by the id passed as input, along with its Equipment
/// instance, if one has been created.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class DeleteEquipment
    : AppCommandBase<DeleteEquipment, DeleteEquipment.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteEquipment(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteEquipment.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="equipmentConfigurationId">
        /// The primary key identifier of the Engineering entity to be deleted.
        /// </param>
        public Request(Guid equipmentConfigurationId)
        {
            EquipmentConfigurationId = equipmentConfigurationId;
        }

        /// <summary>
        /// The primary key identifier of the Engineering entity to be deleted.
        /// </summary>
        public Guid EquipmentConfigurationId { get; }

        /// <summary>
        /// The natural key identifier of the Engineering entity to be deleted. Maximum length: 255
        /// </summary>
        public string? EquipmentConfigurationNId { get; init; }
    }
}
