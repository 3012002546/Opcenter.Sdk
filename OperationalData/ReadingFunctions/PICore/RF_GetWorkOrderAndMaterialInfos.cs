using Opcenter.Sdk.OperationalData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.OperationalData.ReadingFunctions.PICore;

/// <summary>
/// Retrieves the main properties of the specified Work Order. If no Work Order is specified, the reading
/// function returns the list of Work Masters defined in the system.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class RF_GetWorkOrderAndMaterialInfos
    : ReadingFunctionBase<RF_GetWorkOrderAndMaterialInfos, RF_GetWorkOrderAndMaterialInfos.Request, RF_GetWorkOrderAndMaterialInfos.Response>
{
    private RF_GetWorkOrderAndMaterialInfos()
    {
    }

    /// <summary>
    /// Input parameters for RF_GetWorkOrderAndMaterialInfos.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// The unique key identifier of the Work Order.
        /// </summary>
        public Guid? WorkOrderId { get; init; }
    }

    /// <summary>
    /// One record returned by RF_GetWorkOrderAndMaterialInfos.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The unique key identifier of the Work Order.
        /// </summary>
        public Guid? Id { get; init; }

        /// <summary>
        /// The natural key identifier of the Work Order. Maximum length: 255
        /// </summary>
        public string? NId { get; init; }

        /// <summary>
        /// The name assigned to the Work Order. Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The natural key identifier of the Equipment. Maximum length: 255
        /// </summary>
        public string? EquipmentNId { get; init; }

        /// <summary>
        /// TRUE if the Work Order is frozen; FALSE otherwise.
        /// </summary>
        public bool? IsFrozen { get; init; }

        /// <summary>
        /// The natural key identifier of the Material to be produced by the Work Order. Maximum length: 255
        /// </summary>
        public string? MaterialNId { get; init; }

        /// <summary>
        /// The revision of the Material to be produced by the Work Order. Maximum length: 128.
        /// </summary>
        public string? MaterialRevision { get; init; }

        /// <summary>
        /// The quantity of Material to be produced by the Work Order.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.QuantityParameterType? Quantity { get; init; }

        /// <summary>
        /// The status of the Work Order.
        /// </summary>
        public StatusTypeParameterType? Status { get; init; }

        /// <summary>
        /// The natural key identifier of the Work Order Template used to create the Work Order. The Default
        /// template is used whenever a template is not specified. Maximum length: 255
        /// </summary>
        public string? TemplateNId { get; init; }

        /// <summary>
        /// The natural identifier of the Order. Maximum length: 255
        /// </summary>
        public string? OrderNId { get; init; }

        /// <summary>
        /// The actual quantity of the Work Order.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.QuantityParameterType? ActualQuantity { get; init; }

        /// <summary>
        /// The planned start time of the Work Order.
        /// </summary>
        public DateTimeOffset? PlannedStartTime { get; init; }

        /// <summary>
        /// The planned end time of the Work Order.
        /// </summary>
        public DateTimeOffset? PlannedEndTime { get; init; }

        /// <summary>
        /// The actual start time of the Work Order.
        /// </summary>
        public DateTimeOffset? ActualStartTime { get; init; }

        /// <summary>
        /// The actual end time of the Work Order.
        /// </summary>
        public DateTimeOffset? ActualEndTime { get; init; }

        /// <summary>
        /// The Data Segregation tags of Work Order.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.PICore.Contracts.SegregationTagType>? SegregationTags { get; init; }

        /// <summary>
        /// The natural identifier of the Work Master that is the source of the Work Order. Maximum length:
        /// 255
        /// </summary>
        public string? WorkMasterNId { get; init; }

        /// <summary>
        /// The Priority of the Work Order.
        /// </summary>
        public int? Priority { get; init; }

        /// <summary>
        /// The time of the last update of the Work Order.
        /// </summary>
        public DateTimeOffset? LastUpdatedOn { get; init; }

        /// <summary>
        /// The time of creation of the Work Order.
        /// </summary>
        public DateTimeOffset? CreatedOn { get; init; }

        /// <summary>
        /// The revision of the Work Master that is the source of the Work Order. An empty field implies the
        /// use of the current revision of the work master. Maximum length: 128.
        /// </summary>
        public string? WorkMasterRevision { get; init; }

        /// <summary>
        /// Type of activity. Maximum length: 255
        /// </summary>
        public string? Type { get; init; }

        /// <summary>
        /// The name of the Material. Maximum length: 255
        /// </summary>
        public string? MaterialName { get; init; }

        /// <summary>
        /// Additional information on the Work Order. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The full name of the entity : Siemens.SimaticIT.OperationalData.UDM_OP.OPModel.DataModel.WorkOrder
        /// Maximum length: 255
        /// </summary>
        public string? EntityType { get; init; }

        /// <summary>
        /// The natural key identifier of the Material Lot. Maximum length: 255
        /// </summary>
        public string? LotNId { get; init; }

        /// <summary>
        /// TRUE if Work Order can be physically deleted; FALSE otherwise
        /// </summary>
        public bool? ToBeCleaned { get; init; }
    }
}
