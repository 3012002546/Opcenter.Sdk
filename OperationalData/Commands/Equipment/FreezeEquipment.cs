namespace Opcenter.Sdk.OperationalData.Commands.Equipment;

/// <summary>
/// Configures the Equipment to be read-only by setting the IsFrozen attribute to True. The Equipment is
/// identified by the Equipment Configuration Id, starting from which it has been created.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class FreezeEquipment
    : AppCommandBase<FreezeEquipment, FreezeEquipment.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public FreezeEquipment(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for FreezeEquipment.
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
}
