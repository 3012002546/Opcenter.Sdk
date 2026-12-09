namespace Opcenter.Sdk.OperationalData.Commands.Equipment;

/// <summary>
/// Creates an instance of Equipment, starting from the specified Equipment Configuration. One instance can be
/// created from each Equipment Configuration.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class CreateEquipment
    : AppCommandBase<CreateEquipment, CreateEquipment.Request, CreateEquipment.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateEquipment(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateEquipment.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="equipmentConfigurationId">
        /// The primary key identifier of the Equipment Configuration.
        /// </param>
        public Request(Guid equipmentConfigurationId)
        {
            EquipmentConfigurationId = equipmentConfigurationId;
        }

        /// <summary>
        /// The primary key identifier of the Equipment Configuration.
        /// </summary>
        public Guid EquipmentConfigurationId { get; }
    }

    /// <summary>
    /// The result returned by CreateEquipment.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the Equipment that has been created.
        /// </summary>
        public Guid? EquipmentId { get; init; }
    }
}
