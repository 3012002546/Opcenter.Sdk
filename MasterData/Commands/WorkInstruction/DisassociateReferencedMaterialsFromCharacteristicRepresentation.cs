namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Removes the association between one or more referenced Materials and a Characteristic Representation.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class DisassociateReferencedMaterialsFromCharacteristicRepresentation
    : AppCommandBase<DisassociateReferencedMaterialsFromCharacteristicRepresentation, DisassociateReferencedMaterialsFromCharacteristicRepresentation.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DisassociateReferencedMaterialsFromCharacteristicRepresentation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DisassociateReferencedMaterialsFromCharacteristicRepresentation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="characteristicRepresentationId">
        /// Identifier of the Characteristic Representation.
        /// </param>
        /// <param name="referencedMaterials">
        /// List of the referenced Materials.
        /// </param>
        public Request(
            Guid characteristicRepresentationId,
            List<Opcenter.Sdk.MasterData.Entitys.Types.CHR_MS.Contracts.Material> referencedMaterials)
        {
            ArgumentNullException.ThrowIfNull(referencedMaterials);

            CharacteristicRepresentationId = characteristicRepresentationId;
            ReferencedMaterials = referencedMaterials;
        }

        /// <summary>
        /// Identifier of the Characteristic Representation.
        /// </summary>
        public Guid CharacteristicRepresentationId { get; }

        /// <summary>
        /// List of the referenced Materials.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.CHR_MS.Contracts.Material> ReferencedMaterials { get; }
    }
}
