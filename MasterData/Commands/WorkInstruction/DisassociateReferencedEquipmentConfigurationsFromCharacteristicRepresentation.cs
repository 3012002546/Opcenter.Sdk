namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Removes the association between one or more referenced Equipment and a Characteristic Representation.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class DisassociateReferencedEquipmentConfigurationsFromCharacteristicRepresentation
    : AppCommandBase<DisassociateReferencedEquipmentConfigurationsFromCharacteristicRepresentation, DisassociateReferencedEquipmentConfigurationsFromCharacteristicRepresentation.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DisassociateReferencedEquipmentConfigurationsFromCharacteristicRepresentation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DisassociateReferencedEquipmentConfigurationsFromCharacteristicRepresentation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="characteristicRepresentationId">
        /// Identifier of the Characteristic Representation.
        /// </param>
        /// <param name="referencedEquipmentNIds">
        /// List of the referenced Manufacturing Equipment NIds.
        /// </param>
        public Request(Guid characteristicRepresentationId, List<string> referencedEquipmentNIds)
        {
            ArgumentNullException.ThrowIfNull(referencedEquipmentNIds);

            CharacteristicRepresentationId = characteristicRepresentationId;
            ReferencedEquipmentNIds = referencedEquipmentNIds;
        }

        /// <summary>
        /// Identifier of the Characteristic Representation.
        /// </summary>
        public Guid CharacteristicRepresentationId { get; }

        /// <summary>
        /// List of the referenced Manufacturing Equipment NIds.
        /// </summary>
        public List<string> ReferencedEquipmentNIds { get; }
    }
}
