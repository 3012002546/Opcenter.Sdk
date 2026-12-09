using Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Associates one or more Materials to a Characteristic Representation. These Materials will be used as
/// reference during the execution of a Quality Inspection. Note This command does not verify if the Material
/// is also available in the system.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class AssociateReferencedMaterialsToCharacteristicRepresentation
    : AppCommandBase<AssociateReferencedMaterialsToCharacteristicRepresentation, AssociateReferencedMaterialsToCharacteristicRepresentation.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AssociateReferencedMaterialsToCharacteristicRepresentation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AssociateReferencedMaterialsToCharacteristicRepresentation.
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

        /// <summary>
        /// The quantity of sample to be collected and the Unit of Measure to express the quantity.
        /// </summary>
        public QuantityParameterType? SampleQuantity { get; init; }
    }
}
