namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// Adds a list of Equipment Configurations to a specified Equipment Group Configuration.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class AssociateEquipmentConfigurationsWithEquipmentGroupConfiguration
    : AppCommandBase<AssociateEquipmentConfigurationsWithEquipmentGroupConfiguration, AssociateEquipmentConfigurationsWithEquipmentGroupConfiguration.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AssociateEquipmentConfigurationsWithEquipmentGroupConfiguration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AssociateEquipmentConfigurationsWithEquipmentGroupConfiguration.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="equipmentGroupConfigurationId">
        /// The primary key identifier of the Equipment Group Configuration to be updated.
        /// </param>
        /// <param name="equipmentConfigurationIds">
        /// The list of the primary key identifiers of the Equipment Configurations to be added.
        /// </param>
        public Request(Guid equipmentGroupConfigurationId, List<Guid> equipmentConfigurationIds)
        {
            ArgumentNullException.ThrowIfNull(equipmentConfigurationIds);

            EquipmentGroupConfigurationId = equipmentGroupConfigurationId;
            EquipmentConfigurationIds = equipmentConfigurationIds;
        }

        /// <summary>
        /// The primary key identifier of the Equipment Group Configuration to be updated.
        /// </summary>
        public Guid EquipmentGroupConfigurationId { get; }

        /// <summary>
        /// The list of the primary key identifiers of the Equipment Configurations to be added.
        /// </summary>
        public List<Guid> EquipmentConfigurationIds { get; }
    }
}
