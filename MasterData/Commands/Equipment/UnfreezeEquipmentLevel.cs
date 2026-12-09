namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// To remove the read-only setting from the Equipment Configuration Level by setting the IsFrozen attribute
/// to False. This means that the Equipment Configuration Level can be edited and modified.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class UnfreezeEquipmentLevel
    : AppCommandBase<UnfreezeEquipmentLevel, UnfreezeEquipmentLevel.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UnfreezeEquipmentLevel(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UnfreezeEquipmentLevel.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Equipment Configuration Level.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Equipment Configuration Level.
        /// </summary>
        public Guid Id { get; }
    }
}
