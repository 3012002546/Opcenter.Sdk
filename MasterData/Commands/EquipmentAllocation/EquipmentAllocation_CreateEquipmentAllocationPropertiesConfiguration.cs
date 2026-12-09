namespace Opcenter.Sdk.MasterData.Commands.EquipmentAllocation;

/// <summary>
/// Creates extended Equipment Allocation properties for the given Equipment Configuration if none exists.
/// List of properties:
/// </summary>
[OpcenterApp(OpcenterApps.EquipmentAllocation)]
public sealed class EquipmentAllocation_CreateEquipmentAllocationPropertiesConfiguration
    : AppCommandBase<EquipmentAllocation_CreateEquipmentAllocationPropertiesConfiguration, EquipmentAllocation_CreateEquipmentAllocationPropertiesConfiguration.Request, EquipmentAllocation_CreateEquipmentAllocationPropertiesConfiguration.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public EquipmentAllocation_CreateEquipmentAllocationPropertiesConfiguration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for EquipmentAllocation_CreateEquipmentAllocationPropertiesConfiguration.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="equipmentConfigurationNId">
        /// The natural key identifier of the Equipment Configuration. Maximum length: 255
        /// </param>
        public Request(string equipmentConfigurationNId)
        {
            ArgumentNullException.ThrowIfNull(equipmentConfigurationNId);

            EquipmentConfigurationNId = equipmentConfigurationNId;
        }

        /// <summary>
        /// The natural key identifier of the Equipment Configuration. Maximum length: 255
        /// </summary>
        public string EquipmentConfigurationNId { get; }
    }

    /// <summary>
    /// The result returned by EquipmentAllocation_CreateEquipmentAllocationPropertiesConfiguration.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the facet, created by this command, representing the Equipment
        /// Allocation Properties of the given Equipment Configuration.
        /// </summary>
        public Guid? EquipmentAllocationPropertiesConfigurationId { get; init; }
    }
}
