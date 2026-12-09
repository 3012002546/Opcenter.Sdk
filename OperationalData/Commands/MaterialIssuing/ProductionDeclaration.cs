using Opcenter.Sdk.OperationalData.Entitys.Types.MaterialIssuing_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.MaterialIssuing;

/// <summary>
/// Produces a new Material Tracking Unit or overrides the quantity of an existing MTU, then records the
/// Material Contribution, linked to the consumed MTUs.
/// </summary>
[OpcenterApp(OpcenterApps.MaterialIssuing)]
public sealed class ProductionDeclaration
    : AppCommandBase<ProductionDeclaration, ProductionDeclaration.Request, ProductionDeclaration.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ProductionDeclaration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ProductionDeclaration.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="producedMaterialInfo">
        /// Information about the MTU to produce.
        /// </param>
        /// <param name="workOrderOperationNId">
        /// The NId of the WorkOrderOperation related to the Production Task. Maximum length: 255
        /// </param>
        /// <param name="workOrderNId">
        /// The NId of the WorkOrder related to the Production Task. Maximum length: 255
        /// </param>
        public Request(
            Opcenter.Sdk.OperationalData.Entitys.Types.MaterialIssuing_OP.Contracts.ProducedMTUFromMaterialRequirement producedMaterialInfo,
            string workOrderOperationNId,
            string workOrderNId)
        {
            ArgumentNullException.ThrowIfNull(producedMaterialInfo);
            ArgumentNullException.ThrowIfNull(workOrderOperationNId);
            ArgumentNullException.ThrowIfNull(workOrderNId);

            ProducedMaterialInfo = producedMaterialInfo;
            WorkOrderOperationNId = workOrderOperationNId;
            WorkOrderNId = workOrderNId;
        }

        /// <summary>
        /// Information about the MTU to produce.
        /// </summary>
        public ProducedMTUFromMaterialRequirement ProducedMaterialInfo { get; }

        /// <summary>
        /// The NId of the WorkOrderOperation related to the Production Task. Maximum length: 255
        /// </summary>
        public string WorkOrderOperationNId { get; }

        /// <summary>
        /// The NId of the WorkOrder related to the Production Task. Maximum length: 255
        /// </summary>
        public string WorkOrderNId { get; }

        /// <summary>
        /// Custom Properties that the System Integrator can use to customize the firing of the
        /// MTUOperationCompleted Event whenever a functional transaction related to the Material Contribution
        /// happens.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeCreate>? ContributionCustomFields { get; init; }

        /// <summary>
        /// The NId of the MTU. If the field is empty then a new MTU will be created otherwise the quantity is
        /// increased with the quantity of the produced material. Maximum length: 255
        /// </summary>
        public string? MTUNId { get; init; }

        /// <summary>
        /// The NId of the Material Tracking Unit Template to be used when creating a brand new produced MTU.
        /// Maximum length: 255
        /// </summary>
        public string? MTUTemplate { get; init; }

        /// <summary>
        /// (Optional) A tag relevant to identify the involved input Actual Materials in the production and
        /// the output Material Requirement to be produced. Specifications: If this Parameter is empty, the
        /// Production Task: � considers that all Input Actual Materials (related to the Material Requirements
        /// of the Work Order Operation) are relevant for the context of Production Task. � expects to find
        /// only one Output Material Requirement for the Work Order Operation: it defines what the Production
        /// Task will produce. Maximum length: 255
        /// </summary>
        public string? ProductionTag { get; init; }

        /// <summary>
        /// Custom Properties that the System Integrator can use to customize the firing of the
        /// MTUOperationCompleted event when a Material Production functional transaction happens.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeCreate>? ProductionCustomFields { get; init; }

        /// <summary>
        /// The Id of the Task in the context of which this Command is being executed.
        /// </summary>
        public Guid? TaskId { get; init; }

        /// <summary>
        /// A flag to mark if the Produced MTU will be associated to a Lot.
        /// </summary>
        public bool? AssociateLot { get; init; }

        /// <summary>
        /// The Natural Identifier of the Lot to which the produced MTU will be associated to, if AssociateLot
        /// set to true. If this Lot does not exist, a new one will be created with the specified Natural
        /// Identifier. Maximum length: 255
        /// </summary>
        public string? MaterialLotNId { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public decimal? ProducedQuantity { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? ProducedQuantityUoM { get; init; }
    }

    /// <summary>
    /// The result returned by ProductionDeclaration.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The Id (GUId) of the produced MTU.
        /// </summary>
        public Guid? MTUId { get; init; }
    }
}
