namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Associates one or more Equipment to a Characteristic Representation. These Equipment will be used as
/// reference during the execution of a Quality Inspection. Note This command does not verify if Equipment is
/// also available in the system.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class AssociateReferencedEquipmentConfigurationsToCharacteristicRepresentation
    : AppCommandBase<AssociateReferencedEquipmentConfigurationsToCharacteristicRepresentation, AssociateReferencedEquipmentConfigurationsToCharacteristicRepresentation.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AssociateReferencedEquipmentConfigurationsToCharacteristicRepresentation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AssociateReferencedEquipmentConfigurationsToCharacteristicRepresentation.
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
        /// List of the referenced Manufacturing equipment NIds.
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
        /// List of the referenced Manufacturing equipment NIds.
        /// </summary>
        public List<string> ReferencedEquipmentNIds { get; }
    }
}
