namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// Creates the Configuration of an Equipment Graph Node. If you specify both the parameters
/// EquipmentConfigurationNId and EquipmentGroupConfigurationNId, the specified Equipment Configuration must
/// belong to the specified Equipment Group Configuration.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class CreateEquipmentGraphNodeConfiguration
    : AppCommandBase<CreateEquipmentGraphNodeConfiguration, CreateEquipmentGraphNodeConfiguration.Request, CreateEquipmentGraphNodeConfiguration.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateEquipmentGraphNodeConfiguration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateEquipmentGraphNodeConfiguration.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="equipmentGraphConfigurationId">
        /// The primary key identifier of the Equipment Graph Configuration.
        /// </param>
        public Request(Guid equipmentGraphConfigurationId)
        {
            EquipmentGraphConfigurationId = equipmentGraphConfigurationId;
        }

        /// <summary>
        /// The primary key identifier of the Equipment Graph Configuration.
        /// </summary>
        public Guid EquipmentGraphConfigurationId { get; }

        /// <summary>
        /// The natural identifier of the Equipment Configuration. Maximum length: 255
        /// </summary>
        public string? EquipmentConfigurationNId { get; init; }

        /// <summary>
        /// The natural identifier of the Equipment Group Configuration. Maximum length: 255
        /// </summary>
        public string? EquipmentGroupConfigurationNId { get; init; }

        /// <summary>
        /// The x-coordinate in the graph.
        /// </summary>
        public int? OffsetX { get; init; }

        /// <summary>
        /// The y-coordinate in the graph.
        /// </summary>
        public int? OffsetY { get; init; }
    }

    /// <summary>
    /// The result returned by CreateEquipmentGraphNodeConfiguration.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primry key identifier of the Equipment Graph Node Configuration that has been created.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
