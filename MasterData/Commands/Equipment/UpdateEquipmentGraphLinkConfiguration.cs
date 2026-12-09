namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// Updates one or more properties of an Equipment Graph Link Configuration.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class UpdateEquipmentGraphLinkConfiguration
    : AppCommandBase<UpdateEquipmentGraphLinkConfiguration, UpdateEquipmentGraphLinkConfiguration.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateEquipmentGraphLinkConfiguration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateEquipmentGraphLinkConfiguration.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Equipment Graph Link Configuration to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Equipment Graph Link Configuration to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The primary key identifier of the new source Equipment Graph Node Configuration to be updated.
        /// </summary>
        public Guid? SourceEquipmentGraphNodeConfigurationId { get; init; }

        /// <summary>
        /// The primary key identifier of the new destination Equipment Graph Node Configuration to be
        /// updated.
        /// </summary>
        public Guid? DestinationEquipmentGraphNodeConfigurationId { get; init; }

        /// <summary>
        /// The new label of the Equipment Graph Link Configuration to be updated. Maximum length: 512.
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
}
