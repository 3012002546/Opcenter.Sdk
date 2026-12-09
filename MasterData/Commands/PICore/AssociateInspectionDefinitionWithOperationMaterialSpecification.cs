using Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Associates an Inspection Definition (Sample Definition) with the Material Specification of the Work Master
/// Operation..
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class AssociateInspectionDefinitionWithOperationMaterialSpecification
    : AppCommandBase<AssociateInspectionDefinitionWithOperationMaterialSpecification, AssociateInspectionDefinitionWithOperationMaterialSpecification.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AssociateInspectionDefinitionWithOperationMaterialSpecification(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AssociateInspectionDefinitionWithOperationMaterialSpecification.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="materialSpecificationId">
        /// The identifier of the Material Specification.
        /// </param>
        /// <param name="inspectionDefinitions">
        /// The list of Inspection Definitions (Sample Definitions) that are associated to the selected
        /// Material Specification. Each Inspection Definition (Sample Definitions) is identified by its
        /// natural identifier, revision and name.
        /// </param>
        public Request(
            Guid materialSpecificationId,
            List<Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.LinkToRevisonedEntity> inspectionDefinitions)
        {
            ArgumentNullException.ThrowIfNull(inspectionDefinitions);

            MaterialSpecificationId = materialSpecificationId;
            InspectionDefinitions = inspectionDefinitions;
        }

        /// <summary>
        /// The identifier of the Material Specification.
        /// </summary>
        public Guid MaterialSpecificationId { get; }

        /// <summary>
        /// The list of Inspection Definitions (Sample Definitions) that are associated to the selected
        /// Material Specification. Each Inspection Definition (Sample Definitions) is identified by its
        /// natural identifier, revision and name.
        /// </summary>
        public List<LinkToRevisonedEntity> InspectionDefinitions { get; }
    }
}
