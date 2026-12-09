namespace Opcenter.Sdk.OperationalData.Commands.PIMaterial;

/// <summary>
/// Starting from a Source Equipment, that must be included in an Equipment Flow, the command retrieves all
/// the Equipment, contained in the flow, that can be used as destination for a move operation. Furthermore,
/// specifying a Material or a Material Group, you can retrieve the list of destination Equipment that handle
/// a specific Material or group of materials.
/// </summary>
[OpcenterApp(OpcenterApps.PIMaterial)]
public sealed class PIMaterial_GetDestinationEquipmetFromSourceEquipment
    : AppCommandBase<PIMaterial_GetDestinationEquipmetFromSourceEquipment, PIMaterial_GetDestinationEquipmetFromSourceEquipment.Request, PIMaterial_GetDestinationEquipmetFromSourceEquipment.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public PIMaterial_GetDestinationEquipmetFromSourceEquipment(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for PIMaterial_GetDestinationEquipmetFromSourceEquipment.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="sourceEquipmentNId">
        /// The natural identifier of the source Equipment. Maximum length: 255
        /// </param>
        /// <param name="equipmentFlowNId">
        /// The natural identifier of the Equipment flow the source Equipment belongs to. Maximum length: 255
        /// </param>
        public Request(string sourceEquipmentNId, string equipmentFlowNId)
        {
            ArgumentNullException.ThrowIfNull(sourceEquipmentNId);
            ArgumentNullException.ThrowIfNull(equipmentFlowNId);

            SourceEquipmentNId = sourceEquipmentNId;
            EquipmentFlowNId = equipmentFlowNId;
        }

        /// <summary>
        /// The natural identifier of the source Equipment. Maximum length: 255
        /// </summary>
        public string SourceEquipmentNId { get; }

        /// <summary>
        /// The natural identifier of the Equipment flow the source Equipment belongs to. Maximum length: 255
        /// </summary>
        public string EquipmentFlowNId { get; }

        /// <summary>
        /// The natural identifier of the Material that can be handled by the destination Equipment . Maximum
        /// length: 255
        /// </summary>
        public string? AllowedMaterialNId { get; init; }

        /// <summary>
        /// The natural identifier of the Material group that can be handled by the destination Equipment .
        /// Maximum length: 255
        /// </summary>
        public string? AlloweMaterialGroupNId { get; init; }
    }

    /// <summary>
    /// The result returned by PIMaterial_GetDestinationEquipmetFromSourceEquipment.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of the natural identifiers of the Equipment that are part of the Equipment Flow.The list
        /// of Equipment is retrieved starting from the specified Source Equipment, and according to the
        /// specified Material or Material Group. The returned list is empty when no destination Equipment
        /// handles the specified Material or Material Group.
        /// </summary>
        public List<string>? EquipmentNIds { get; init; }
    }
}
