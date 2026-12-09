namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// Configures the Equipment Configuration to be read-only by setting the IsFrozen attribute to True. This
/// means that the Equipment Configuration cannot be edited and modified.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class FreezeEquipmentConfiguration
    : AppCommandBase<FreezeEquipmentConfiguration, FreezeEquipmentConfiguration.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public FreezeEquipmentConfiguration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for FreezeEquipmentConfiguration.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Equipment Configuration.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Equipment Configuration.
        /// </summary>
        public Guid Id { get; }
    }
}
