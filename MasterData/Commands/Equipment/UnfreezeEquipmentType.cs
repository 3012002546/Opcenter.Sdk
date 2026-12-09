namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// Configures the Equipment Type to be modified by setting the IsFrozen attribute to False. This means that
/// the Equipment Type can be edited and modified.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class UnfreezeEquipmentType
    : AppCommandBase<UnfreezeEquipmentType, UnfreezeEquipmentType.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UnfreezeEquipmentType(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UnfreezeEquipmentType.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Equipment Type.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Equipment Type.
        /// </summary>
        public Guid Id { get; }
    }
}
