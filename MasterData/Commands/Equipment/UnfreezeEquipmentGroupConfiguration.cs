namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// Removes the read-only setting from the Equipment Group Configuration by setting the attribute IsFrozen to
/// False.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class UnfreezeEquipmentGroupConfiguration
    : AppCommandBase<UnfreezeEquipmentGroupConfiguration, UnfreezeEquipmentGroupConfiguration.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UnfreezeEquipmentGroupConfiguration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UnfreezeEquipmentGroupConfiguration.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Equipment Group Configuration.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Equipment Group Configuration.
        /// </summary>
        public Guid Id { get; }
    }
}
