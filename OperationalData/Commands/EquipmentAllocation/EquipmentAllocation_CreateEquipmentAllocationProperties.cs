namespace Opcenter.Sdk.OperationalData.Commands.EquipmentAllocation;

/// <summary>
/// Creates extended Equipment Allocation properties for the given Equipment if none exists. The command
/// performs the following checks:
/// </summary>
[OpcenterApp(OpcenterApps.EquipmentAllocation)]
public sealed class EquipmentAllocation_CreateEquipmentAllocationProperties
    : AppCommandBase<EquipmentAllocation_CreateEquipmentAllocationProperties, EquipmentAllocation_CreateEquipmentAllocationProperties.Request, EquipmentAllocation_CreateEquipmentAllocationProperties.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public EquipmentAllocation_CreateEquipmentAllocationProperties(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for EquipmentAllocation_CreateEquipmentAllocationProperties.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="equipmentNId">
        /// The natural key identifier of the Equipment. Maximum length: 255
        /// </param>
        public Request(string equipmentNId)
        {
            ArgumentNullException.ThrowIfNull(equipmentNId);

            EquipmentNId = equipmentNId;
        }

        /// <summary>
        /// The natural key identifier of the Equipment. Maximum length: 255
        /// </summary>
        public string EquipmentNId { get; }
    }

    /// <summary>
    /// The result returned by EquipmentAllocation_CreateEquipmentAllocationProperties.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the facet, created by this command, representing the Allocation
        /// Properties of the given Equipment.
        /// </summary>
        public Guid? EquipmentAllocationPropertiesId { get; init; }
    }
}
