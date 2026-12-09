namespace Opcenter.Sdk.MasterData.Commands.WIForOPCUA;

/// <summary>
/// Disassociates the Automation Node Instance from a Characteristic Representation.
/// </summary>
[OpcenterApp(OpcenterApps.WIForOPCUA)]
public sealed class WIForOPCUA_DisassociateAutomationNodeInstanceFromCharacteristicRepresentation
    : AppCommandBase<WIForOPCUA_DisassociateAutomationNodeInstanceFromCharacteristicRepresentation, WIForOPCUA_DisassociateAutomationNodeInstanceFromCharacteristicRepresentation.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public WIForOPCUA_DisassociateAutomationNodeInstanceFromCharacteristicRepresentation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for WIForOPCUA_DisassociateAutomationNodeInstanceFromCharacteristicRepresentation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="characteristicRepresentationId">
        /// The identifier of the Characteristic Representation.
        /// </param>
        /// <param name="equipmentNIds">
        /// A list of multiple Equipment (their natural identifier) that were used as Reference for the
        /// Characteristic Representation.
        /// </param>
        public Request(Guid characteristicRepresentationId, List<string> equipmentNIds)
        {
            ArgumentNullException.ThrowIfNull(equipmentNIds);

            CharacteristicRepresentationId = characteristicRepresentationId;
            EquipmentNIds = equipmentNIds;
        }

        /// <summary>
        /// The identifier of the Characteristic Representation.
        /// </summary>
        public Guid CharacteristicRepresentationId { get; }

        /// <summary>
        /// A list of multiple Equipment (their natural identifier) that were used as Reference for the
        /// Characteristic Representation.
        /// </summary>
        public List<string> EquipmentNIds { get; }
    }
}
