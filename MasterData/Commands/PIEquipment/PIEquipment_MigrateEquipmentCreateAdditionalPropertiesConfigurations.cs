namespace Opcenter.Sdk.MasterData.Commands.PIEquipment;

/// <summary>
/// This command will add a ProcessAdditionalPropertiesConfiguration Facet to all EquipmentConfigurations, to
/// add process properties.
/// </summary>
[OpcenterApp(OpcenterApps.PIEquipment)]
public sealed class PIEquipment_MigrateEquipmentCreateAdditionalPropertiesConfigurations
    : AppCommandBase<PIEquipment_MigrateEquipmentCreateAdditionalPropertiesConfigurations, PIEquipment_MigrateEquipmentCreateAdditionalPropertiesConfigurations.Request, PIEquipment_MigrateEquipmentCreateAdditionalPropertiesConfigurations.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public PIEquipment_MigrateEquipmentCreateAdditionalPropertiesConfigurations(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for PIEquipment_MigrateEquipmentCreateAdditionalPropertiesConfigurations.
    /// </summary>
    public sealed class Request
    {
    }

    /// <summary>
    /// The result returned by PIEquipment_MigrateEquipmentCreateAdditionalPropertiesConfigurations.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The number of EquipmentConfigurations that were successfully extended.
        /// </summary>
        public int? NbProcessed { get; init; }

        /// <summary>
        /// The number of EquipmentConfigurations that failed to be extended.
        /// </summary>
        public int? NbFailed { get; init; }
    }
}
