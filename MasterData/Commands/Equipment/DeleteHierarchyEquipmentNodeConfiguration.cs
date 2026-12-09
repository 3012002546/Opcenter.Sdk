namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// Deletes a Hierarchy Equipment Node Configuration.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class DeleteHierarchyEquipmentNodeConfiguration
    : AppCommandBase<DeleteHierarchyEquipmentNodeConfiguration, DeleteHierarchyEquipmentNodeConfiguration.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteHierarchyEquipmentNodeConfiguration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteHierarchyEquipmentNodeConfiguration.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary identifier of the Hierarchy Equipment Graph Node to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary identifier of the Hierarchy Equipment Graph Node to be updated.
        /// </summary>
        public Guid Id { get; }
    }
}
