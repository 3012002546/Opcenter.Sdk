namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// Removes the specified Equipment Configuration from the specified list of Equipment Group Configuration.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class DisassociateEquipmentGroupConfigurationsFromEquipmentConfiguration
    : AppCommandBase<DisassociateEquipmentGroupConfigurationsFromEquipmentConfiguration, DisassociateEquipmentGroupConfigurationsFromEquipmentConfiguration.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DisassociateEquipmentGroupConfigurationsFromEquipmentConfiguration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DisassociateEquipmentGroupConfigurationsFromEquipmentConfiguration.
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
        /// The primary key identifier of the Equipment Configuration to be removed.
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
        /// The primary key identifier of the Equipment Configuration to be removed.
        /// </summary>
        public Guid EquipmentConfigurationId { get; }
    }
}
