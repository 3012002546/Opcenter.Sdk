namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// Adds the specified Equipment Configuration to different Equipment Group Configurations.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class AssociateEquipmentGroupConfigurationsWithEquipmentConfiguration
    : AppCommandBase<AssociateEquipmentGroupConfigurationsWithEquipmentConfiguration, AssociateEquipmentGroupConfigurationsWithEquipmentConfiguration.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AssociateEquipmentGroupConfigurationsWithEquipmentConfiguration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AssociateEquipmentGroupConfigurationsWithEquipmentConfiguration.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="equipmentGroupConfigurationIds">
        /// The list of primary key identifiers of the Equipment Group Configurations to be updated.
        /// </param>
        /// <param name="equipmentConfigurationId">
        /// The primary key identifier of the Equipment Configuration to be added.
        /// </param>
        public Request(List<Guid> equipmentGroupConfigurationIds, Guid equipmentConfigurationId)
        {
            ArgumentNullException.ThrowIfNull(equipmentGroupConfigurationIds);

            EquipmentGroupConfigurationIds = equipmentGroupConfigurationIds;
            EquipmentConfigurationId = equipmentConfigurationId;
        }

        /// <summary>
        /// The list of primary key identifiers of the Equipment Group Configurations to be updated.
        /// </summary>
        public List<Guid> EquipmentGroupConfigurationIds { get; }

        /// <summary>
        /// The primary key identifier of the Equipment Configuration to be added.
        /// </summary>
        public Guid EquipmentConfigurationId { get; }
    }
}
