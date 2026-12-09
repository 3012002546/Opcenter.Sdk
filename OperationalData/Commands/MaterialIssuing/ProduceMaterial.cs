namespace Opcenter.Sdk.OperationalData.Commands.MaterialIssuing;

/// <summary>
/// Performs a production of MTU based on a Material Requirement (one with the direction OUTPUT and matching
/// the given ProductionTag if specified) of a Work Order Operation. The properties of the produced MTU are
/// defined by the Material Requirement properties, OR by the input parameters.
/// </summary>
[OpcenterApp(OpcenterApps.MaterialIssuing)]
public sealed class ProduceMaterial
    : AppCommandBase<ProduceMaterial, ProduceMaterial.Request, ProduceMaterial.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ProduceMaterial(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ProduceMaterial.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="workOrderNId">
        /// The NId of the WorkOrder related to the Production Task. Maximum length: 255
        /// </param>
        /// <param name="workOrderOperationNId">
        /// The NId of the WorkOrderOperation related to the Production Task. Maximum length: 255
        /// </param>
        public Request(string workOrderNId, string workOrderOperationNId)
        {
            ArgumentNullException.ThrowIfNull(workOrderNId);
            ArgumentNullException.ThrowIfNull(workOrderOperationNId);

            WorkOrderNId = workOrderNId;
            WorkOrderOperationNId = workOrderOperationNId;
        }

        /// <summary>
        /// The NId of the WorkOrder related to the Production Task. Maximum length: 255
        /// </summary>
        public string WorkOrderNId { get; }

        /// <summary>
        /// The NId of the WorkOrderOperation related to the Production Task. Maximum length: 255
        /// </summary>
        public string WorkOrderOperationNId { get; }

        /// <summary>
        /// The NId of the Equipment in which the production is done. Maximum length: 255
        /// </summary>
        public string? EquipmentNId { get; init; }

        /// <summary>
        /// The NId of the produced MTU. Maximum length: 255
        /// </summary>
        public string? MTUNId { get; init; }

        /// <summary>
        /// The NId of the Material Tracking Unit Template to be used when creating a brand new produced MTU.
        /// Maximum length: 255
        /// </summary>
        public string? MTUTemplate { get; init; }

        /// <summary>
        /// (Optional) A tag relevant to identify the involved input Actual Materials in the production and
        /// the output Material Requirement to be produced. If this Parameter is empty, the Production Task: �
        /// considers that all Input Actual Materials (related to the Material Requirements of the Work Order
        /// Operation) are relevant for the context of Production Task. � expects to find only one Output
        /// Material Requirement for the Work Order Operation: it defines what the Production Task will
        /// produce. Maximum length: 255
        /// </summary>
        public string? ProductionTag { get; init; }

        /// <summary>
        /// A code identifying the reason why the Production Task is executed. At runtime, the performed
        /// production is notified to external systems including the Reason Code. Maximum length: 255
        /// </summary>
        public string? ReasonCode { get; init; }

        /// <summary>
        /// The real Quantity of the produced Material obtained by measuring the Quantity in real life. This
        /// is not the Quantity of the produced Material that is in the Material Requirements list.
        /// </summary>
        public decimal? ProducedQuantity { get; init; }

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
        /// - Maximum length: 255
        /// </summary>
        public string? ProducedQuantityUoM { get; init; }

        /// <summary>
        /// The Natural Identifier of the Material which will be produced. Maximum length: 255
        /// </summary>
        public string? MaterialNId { get; init; }

        /// <summary>
        /// The Revision of the Material which we produce. Maximum length: 255
        /// </summary>
        public string? MaterialRevision { get; init; }

        /// <summary>
        /// The Sequence of the Material.
        /// </summary>
        public int? Sequence { get; init; }
    }

    /// <summary>
    /// The result returned by ProduceMaterial.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The Id (GUId) of the produced MTU.
        /// </summary>
        public Guid? ProducedMTUId { get; init; }
    }
}
