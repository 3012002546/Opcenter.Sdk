namespace Opcenter.Sdk.OperationalData.Commands.Equipment;

/// <summary>
/// Synchronizes all Equipment Graph Configurations with the runtime Equipment Graphs. The type of Equipment
/// Graph is specified by the input Type parameter, whose possible values are Hierarchy and Flow.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class SynchronizeEquipmentGraph
    : AppCommandBase<SynchronizeEquipmentGraph, SynchronizeEquipmentGraph.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SynchronizeEquipmentGraph(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SynchronizeEquipmentGraph.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="type">
        /// The Type of the Equipment Graph. Possible values are Hierarchy and Flow. Maximum length: 255
        /// </param>
        public Request(string type)
        {
            ArgumentNullException.ThrowIfNull(type);

            Type = type;
        }

        /// <summary>
        /// The Type of the Equipment Graph. Possible values are Hierarchy and Flow. Maximum length: 255
        /// </summary>
        public string Type { get; }
    }
}
