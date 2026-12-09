namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// Removes the read-only setting from the Equipment Configuration by setting the IsFrozen attribute to False.
/// This means that the Equipment Configuration can be edited and modified.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class UnfreezeEquipmentConfiguration
    : AppCommandBase<UnfreezeEquipmentConfiguration, UnfreezeEquipmentConfiguration.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UnfreezeEquipmentConfiguration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UnfreezeEquipmentConfiguration.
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
