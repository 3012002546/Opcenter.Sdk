namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Removes the association between one or more Characteristic Representations (also called Inspection
/// Definitions) and an Inspection Operation.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class DisassociateCharacteristicRepresentationsFromInspectionOperation
    : AppCommandBase<DisassociateCharacteristicRepresentationsFromInspectionOperation, DisassociateCharacteristicRepresentationsFromInspectionOperation.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DisassociateCharacteristicRepresentationsFromInspectionOperation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DisassociateCharacteristicRepresentationsFromInspectionOperation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="inspectionOperationId">
        /// Identifier of the Inspection Operation.
        /// </param>
        /// <param name="characteristicRepresentationIds">
        /// List of CharacteristicRepresentation identifiers.
        /// </param>
        public Request(Guid inspectionOperationId, List<Guid> characteristicRepresentationIds)
        {
            ArgumentNullException.ThrowIfNull(characteristicRepresentationIds);

            InspectionOperationId = inspectionOperationId;
            CharacteristicRepresentationIds = characteristicRepresentationIds;
        }

        /// <summary>
        /// Identifier of the Inspection Operation.
        /// </summary>
        public Guid InspectionOperationId { get; }

        /// <summary>
        /// List of CharacteristicRepresentation identifiers.
        /// </summary>
        public List<Guid> CharacteristicRepresentationIds { get; }
    }
}
