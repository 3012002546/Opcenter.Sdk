namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// Creates the Configuration of a Link, which is the connection between two Equipment Graph Nodes, in an
/// Equipment Graph. The Equipment Graph Nodes may represent either an Equipment or an Equipment Group.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class CreateEquipmentGraphLinkConfiguration
    : AppCommandBase<CreateEquipmentGraphLinkConfiguration, CreateEquipmentGraphLinkConfiguration.Request, CreateEquipmentGraphLinkConfiguration.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateEquipmentGraphLinkConfiguration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateEquipmentGraphLinkConfiguration.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="sourceEquipmentGraphNodeConfigurationId">
        /// The primary key identifier of the Equipment Graph Node, which is the starting point of the Link.
        /// </param>
        /// <param name="destinationEquipmentGraphNodeConfigurationId">
        /// The primary key identifier of the Equipment Graph Node, which is the ending point of the Link.
        /// </param>
        public Request(Guid sourceEquipmentGraphNodeConfigurationId, Guid destinationEquipmentGraphNodeConfigurationId)
        {
            SourceEquipmentGraphNodeConfigurationId = sourceEquipmentGraphNodeConfigurationId;
            DestinationEquipmentGraphNodeConfigurationId = destinationEquipmentGraphNodeConfigurationId;
        }

        /// <summary>
        /// The primary key identifier of the Equipment Graph Node, which is the starting point of the Link.
        /// </summary>
        public Guid SourceEquipmentGraphNodeConfigurationId { get; }

        /// <summary>
        /// The primary key identifier of the Equipment Graph Node, which is the ending point of the Link.
        /// </summary>
        public Guid DestinationEquipmentGraphNodeConfigurationId { get; }

        /// <summary>
        /// Represents the label of the Equipment Graph Link. Maximum length: 512.
        /// </summary>
        public string? Label { get; init; }

        /// <summary>
        /// The starting point of the link, using the source node as reference. Possible values are: top,
        /// bottom, left, right. For example, TOP means that the link starts from the top of the node. Maximum
        /// length: 255
        /// </summary>
        public string? SourcePosition { get; init; }

        /// <summary>
        /// The ending point of the link, using the destination node as reference. Possible values are: top,
        /// bottom, left, right. For example, TOP means that the link ends at the top of the node. Maximum
        /// length: 255
        /// </summary>
        public string? DestinationPosition { get; init; }
    }

    /// <summary>
    /// The result returned by CreateEquipmentGraphLinkConfiguration.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the Equipment Graph Link Configuration that has been created.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
