namespace Opcenter.Sdk.OperationalData.Commands.PIEquipment;

/// <summary>
/// This command will add a ProcessAdditionalProperties Facet to all Equipments Entities, to add process
/// properties.
/// </summary>
[OpcenterApp(OpcenterApps.PIEquipment)]
public sealed class PIEquipment_MigrateEquipmentCreateAdditionalProperties
    : AppCommandBase<PIEquipment_MigrateEquipmentCreateAdditionalProperties, PIEquipment_MigrateEquipmentCreateAdditionalProperties.Request, PIEquipment_MigrateEquipmentCreateAdditionalProperties.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public PIEquipment_MigrateEquipmentCreateAdditionalProperties(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for PIEquipment_MigrateEquipmentCreateAdditionalProperties.
    /// </summary>
    public sealed class Request
    {
    }

    /// <summary>
    /// The result returned by PIEquipment_MigrateEquipmentCreateAdditionalProperties.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The number of Equipments that were successfully extended.
        /// </summary>
        public int? NbProcessed { get; init; }

        /// <summary>
        /// The number of Equipments that failed to be extended.
        /// </summary>
        public int? NbFailed { get; init; }
    }
}
