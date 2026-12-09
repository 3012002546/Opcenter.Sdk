namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// Updates the link of a Hierarchy Equipment Node Configuration.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class UpdateHierarchyEquipmentNodeConfiguration
    : AppCommandBase<UpdateHierarchyEquipmentNodeConfiguration, UpdateHierarchyEquipmentNodeConfiguration.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateHierarchyEquipmentNodeConfiguration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateHierarchyEquipmentNodeConfiguration.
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

        /// <summary>
        /// The primary identifier of the Equipment Graph Node to be linked or linked to the Hierarchy
        /// Equipment Graph Node to be updated. This parameter can be null: this means that the link between
        /// the two nodes is deleted.
        /// </summary>
        public Guid? ParentEquipmentGraphNodeConfigurationId { get; init; }
    }
}
