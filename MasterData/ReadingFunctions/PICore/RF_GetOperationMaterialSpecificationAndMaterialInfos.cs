using Opcenter.Sdk.MasterData.Entitys.Types.PICore.Contracts;
using Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.MasterData.ReadingFunctions.PICore;

/// <summary>
/// Retrieves the main properties of the specified Operation Material Specification. If no Operation Material
/// Specification is not specified the reading function returns the list of Operation Material Specifications
/// defined in the system.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class RF_GetOperationMaterialSpecificationAndMaterialInfos
    : ReadingFunctionBase<RF_GetOperationMaterialSpecificationAndMaterialInfos, RF_GetOperationMaterialSpecificationAndMaterialInfos.Request, RF_GetOperationMaterialSpecificationAndMaterialInfos.Response>
{
    private RF_GetOperationMaterialSpecificationAndMaterialInfos()
    {
    }

    /// <summary>
    /// Input parameters for RF_GetOperationMaterialSpecificationAndMaterialInfos.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// The unique key identifier of the Operation Material Specification.
        /// </summary>
        public Guid? OperationMaterialSpecificationId { get; init; }

        /// <summary>
        /// The unique key identifier of the Work Master Operation.
        /// </summary>
        public Guid? WorkMasterOperationId { get; init; }
    }

    /// <summary>
    /// One record returned by RF_GetOperationMaterialSpecificationAndMaterialInfos.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The natural identifier of the BoM, from which the Material has been taken. Maximum length: 255
        /// </summary>
        public string? BoMNId { get; init; }

        /// <summary>
        /// The revision of the BoM. Maximum length: 128.
        /// </summary>
        public string? BoMRevision { get; init; }

        /// <summary>
        /// The natural identifier of the Material Group, the Material belongs to. Maximum length: 255
        /// </summary>
        public string? MaterialGroupNId { get; init; }

        /// <summary>
        /// The natural identifier of the Material. Maximum length: 255
        /// </summary>
        public string? MaterialNId { get; init; }

        /// <summary>
        /// The revision of the Material. Maximum length: 128.
        /// </summary>
        public string? MaterialRevision { get; init; }

        /// <summary>
        /// The quantity of Material, in terms of value and unit of measure.
        /// </summary>
        public QuantityParameterType? Quantity { get; init; }

        /// <summary>
        /// The name of the Material. Maximum length: 255
        /// </summary>
        public string? MaterialName { get; init; }

        /// <summary>
        /// The order in which the Material will be used.
        /// </summary>
        public int? Sequence { get; init; }

        /// <summary>
        /// TRUE if the Work Master can be chosen to create a Work Order and its Material Specification
        /// quantity cannot be scaled; FALSE otherwise.
        /// </summary>
        public bool? FixedQuantity { get; init; }

        /// <summary>
        /// To be used if you want to create a relation among different types of entities. Maximum length: 255
        /// </summary>
        public string? SpecificationTag { get; init; }

        /// <summary>
        /// Additional Information on the Material. Maximum length: 255
        /// </summary>
        public string? MaterialDescription { get; init; }

        /// <summary>
        /// TRUE if the OperationMaterialSpecification entity is locked; FALSE otherwise.
        /// </summary>
        public bool? IsLocked { get; init; }

        /// <summary>
        /// TRUE if the OperationMaterialSpecification entity is frozen; FALSE otherwise.
        /// </summary>
        public bool? IsFrozen { get; init; }

        /// <summary>
        /// The time when the OperationMaterialSpecification entity has been created.
        /// </summary>
        public DateTimeOffset? CreatedOn { get; init; }

        /// <summary>
        /// The time when the OperationMaterialSpecification entity has been updated.
        /// </summary>
        public DateTimeOffset? LastUpdatedOn { get; init; }

        /// <summary>
        /// TRUE if the Operation Material Specification can be physically deleted; FALSE otherwise.
        /// </summary>
        public bool? ToBeCleaned { get; init; }

        /// <summary>
        /// The natural identifier of the BoM item. Maximum length: 255
        /// </summary>
        public string? BoMItemNId { get; init; }

        /// <summary>
        /// Specifies how the material will be used. Maximum length: 255
        /// </summary>
        public string? Direction { get; init; }

        /// <summary>
        /// Classifies the material depending on how it is used during the execution. Maximum length: 255
        /// </summary>
        public string? Usage { get; init; }

        /// <summary>
        /// The unique key identifier of the OperationMaterialSpecification entity.
        /// </summary>
        public Guid? Id { get; init; }

        /// <summary>
        /// The natural identifier of the OperationMaterialSpecification entity. Maximum length: 255
        /// </summary>
        public string? NId { get; init; }

        /// <summary>
        /// The unique key identifier of the Work Master Operation, that uses the current Operation Material
        /// Specification.
        /// </summary>
        public Guid? WorkMasterOperation_Id { get; init; }

        /// <summary>
        /// The Parameter Type that stores the details of the Sample Definition to be associated with a
        /// Material Specification of a Work Master Operation.
        /// </summary>
        public InspectionDefinitionsAssociatedToMaterialSpecification? InspectionDefinitionsWithMatSpec { get; init; }
    }
}
