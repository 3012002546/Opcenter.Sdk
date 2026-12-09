namespace Opcenter.Sdk.OperationalData.Commands.Equipment;

/// <summary>
/// Removes the read-only setting from the Equipment by setting the IsFrozen attribute to False. The Equipment
/// is identified by the Equipment Configuration Id, starting from which it has been created.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class UnfreezeEquipment
    : AppCommandBase<UnfreezeEquipment, UnfreezeEquipment.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UnfreezeEquipment(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UnfreezeEquipment.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="equipmentConfigurationId">
        /// The primary key identifier of the Engineering Equipment.
        /// </param>
        public Request(Guid equipmentConfigurationId)
        {
            EquipmentConfigurationId = equipmentConfigurationId;
        }

        /// <summary>
        /// The primary key identifier of the Engineering Equipment.
        /// </summary>
        public Guid EquipmentConfigurationId { get; }
    }
}
