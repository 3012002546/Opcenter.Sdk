namespace Opcenter.Sdk.OperationalData.Commands.EquipmentAllocation;

/// <summary>
/// This command will:
/// </summary>
[OpcenterApp(OpcenterApps.EquipmentAllocation)]
public sealed class EquipmentAllocation_AllocateEquipment
    : AppCommandBase<EquipmentAllocation_AllocateEquipment, EquipmentAllocation_AllocateEquipment.Request, EquipmentAllocation_AllocateEquipment.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public EquipmentAllocation_AllocateEquipment(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for EquipmentAllocation_AllocateEquipment.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="equipmentNIdToAllocate">
        /// The natural key identifier of the Equipment. Maximum length: 255
        /// </param>
        public Request(string equipmentNIdToAllocate)
        {
            ArgumentNullException.ThrowIfNull(equipmentNIdToAllocate);

            EquipmentNIdToAllocate = equipmentNIdToAllocate;
        }

        /// <summary>
        /// The natural key identifier of the Equipment. Maximum length: 255
        /// </summary>
        public string EquipmentNIdToAllocate { get; }

        /// <summary>
        /// The natural key identifier of the Entity to which the Equipment is allocated. Maximum length: 255
        /// </summary>
        public string? EntityNId { get; init; }

        /// <summary>
        /// The Revision of the Entity to which the Equipment is allocated. Maximum length: 128.
        /// </summary>
        public string? EntityRevision { get; init; }

        /// <summary>
        /// The type of the Entity to which the Equipment is allocated. Maximum length: 255
        /// </summary>
        public string? EntityType { get; init; }
    }

    /// <summary>
    /// The result returned by EquipmentAllocation_AllocateEquipment.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the Equipment.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
