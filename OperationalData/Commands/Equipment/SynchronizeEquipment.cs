namespace Opcenter.Sdk.OperationalData.Commands.Equipment;

/// <summary>
/// Synchronizes all Equipment Configurations with the runtime Equipment.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class SynchronizeEquipment
    : AppCommandBase<SynchronizeEquipment, SynchronizeEquipment.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SynchronizeEquipment(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SynchronizeEquipment.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="overwriteRTValues">
        /// In case a property defined on an equipment configuration could be overwritten on the runtime, the
        /// synchronize operation will revert its value to the engineering value.
        /// </param>
        public Request(bool overwriteRTValues)
        {
            OverwriteRTValues = overwriteRTValues;
        }

        /// <summary>
        /// In case a property defined on an equipment configuration could be overwritten on the runtime, the
        /// synchronize operation will revert its value to the engineering value.
        /// </summary>
        public bool OverwriteRTValues { get; }
    }
}
