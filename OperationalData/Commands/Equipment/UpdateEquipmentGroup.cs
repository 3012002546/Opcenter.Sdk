namespace Opcenter.Sdk.OperationalData.Commands.Equipment;

/// <summary>
/// Synchronizes the Equipment Group with the Equipment Group Configuration.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class UpdateEquipmentGroup
    : AppCommandBase<UpdateEquipmentGroup, UpdateEquipmentGroup.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateEquipmentGroup(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateEquipmentGroup.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="equipmentGroupConfigurationId">
        /// The primary key identifier of the Equipment Group Configuration.
        /// </param>
        public Request(Guid equipmentGroupConfigurationId)
        {
            EquipmentGroupConfigurationId = equipmentGroupConfigurationId;
        }

        /// <summary>
        /// The primary key identifier of the Equipment Group Configuration.
        /// </summary>
        public Guid EquipmentGroupConfigurationId { get; }
    }
}
