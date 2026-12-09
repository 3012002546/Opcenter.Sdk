namespace Opcenter.Sdk.OperationalData.Commands.Equipment;

/// <summary>
/// Synchronizes all Equipment Configuration Groups with the runtime Equipment Groups.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class SynchronizeEquipmentGroup
    : AppCommandBase<SynchronizeEquipmentGroup, SynchronizeEquipmentGroup.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SynchronizeEquipmentGroup(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SynchronizeEquipmentGroup.
    /// </summary>
    public sealed class Request
    {
    }
}
