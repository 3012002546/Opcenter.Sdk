namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// Creates one or more Node Configurations of an Equipment Hierarchy.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class CreateHierarchyEquipmentNodeConfigurations
    : AppCommandBase<CreateHierarchyEquipmentNodeConfigurations, CreateHierarchyEquipmentNodeConfigurations.Request, CreateHierarchyEquipmentNodeConfigurations.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateHierarchyEquipmentNodeConfigurations(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateHierarchyEquipmentNodeConfigurations.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// The primary key identifier of the Parent Equipment Graph Node Configuration. If you specify this
        /// property, the new Node Configurations will be children of an existing Node.
        /// </summary>
        public Guid? ParentEquipmentGraphNodeConfigurationId { get; init; }

        /// <summary>
        /// The list of items containing the information that must be used to create the Equipment Graph Node
        /// Configurations. Each item of the list specifies an Equipment and/or an Equipment Group. If the
        /// item specifies an Equipment and an Equipment Group, the Equipment must belong to the Equipment
        /// Group.
        /// </summary>
        public List<string>? EquipmentConfigurations { get; init; }

        /// <summary>
        /// The primary key identifier of the Equipment Graph Node Configuration. If you specify this
        /// property, the new Node Configurations will be root nodes belonging to the same Equipment Graph
        /// Configuration.
        /// </summary>
        public Guid? EquipmentGraphConfigurationId { get; init; }
    }

    /// <summary>
    /// The result returned by CreateHierarchyEquipmentNodeConfigurations.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of primary key identifiers of the Equipment Graph Node Configurations that have been
        /// created.
        /// </summary>
        public List<Guid>? EquipmentGraphNodeConfigurationIds { get; init; }
    }
}
