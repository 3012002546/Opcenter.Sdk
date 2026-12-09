using Opcenter.Sdk.OperationalData.Entitys.Types.PICore_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Resets and/or Updates one or more editable properties of a Work Order and its Work Order Extended. The
/// command resets a property when it has been modified to empty and updates a property when it has been
/// modified to a new value. The command may return the following error codes, during its execution:
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class UpdateWorkOrderExtendedV2
    : AppCommandBase<UpdateWorkOrderExtendedV2, UpdateWorkOrderExtendedV2.Request, UpdateWorkOrderExtendedV2.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateWorkOrderExtendedV2(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateWorkOrderExtendedV2.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Work Order to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Work Order to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The natural key identifier of the Work Order Template. If empty, the default Work Order Template
        /// is used. Maximum length: 255
        /// </summary>
        public string? TemplateNId { get; init; }

        /// <summary>
        /// The name assigned to the Work Order. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Work Order Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The natural identifier of the Work Order Status. Maximum length: 255
        /// </summary>
        public string? StatusNId { get; init; }

        /// <summary>
        /// The natural key identifier of the State Machine to which the Status of the Work Order belongs.
        /// Maximum length: 255
        /// </summary>
        public string? StateMachineNId { get; init; }

        /// <summary>
        /// The natural identifier of the Work Order Material. Maximum length: 255
        /// </summary>
        public string? MaterialNId { get; init; }

        /// <summary>
        /// The revision of the Material. If empty, the current Material revision is used. Maximum length:
        /// 128.
        /// </summary>
        public string? MaterialRevision { get; init; }

        /// <summary>
        /// The quantity of Material in terms of value and Unit of Measure.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.QuantityParameterType? Quantity { get; init; }

        /// <summary>
        /// The natural identifier of the BoM to be associated with the Work Order. Maximum length: 255
        /// </summary>
        public string? BillOfMaterialsNId { get; init; }

        /// <summary>
        /// The revision of the BoM to be associated with the Work Order. If empty, the current BoM revision
        /// is used. Maximum length: 128.
        /// </summary>
        public string? BillOfMaterialsRevision { get; init; }

        /// <summary>
        /// The list of Work Order Operations to be added to the Work Order.
        /// </summary>
        public List<WorkOrderOperationExtended>? WorkOrderOperations { get; init; }

        /// <summary>
        /// The planned start time of the Work Order.
        /// </summary>
        public DateTimeOffset? PlannedStartTime { get; init; }

        /// <summary>
        /// The actual start time of the Work Order.
        /// </summary>
        public DateTimeOffset? ActualStartTime { get; init; }

        /// <summary>
        /// The actual end time of the Work Order.
        /// </summary>
        public DateTimeOffset? ActualEndTime { get; init; }

        /// <summary>
        /// The planned end time of the Work Order.
        /// </summary>
        public DateTimeOffset? PlannedEndTime { get; init; }

        /// <summary>
        /// The actual quantity of Material in terms of value and Unit of Measure.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.QuantityParameterType? ActualQuantity { get; init; }

        /// <summary>
        /// Type of activity. Maximum length: 255
        /// </summary>
        public string? Type { get; init; }

        /// <summary>
        /// The natural key identifier of the Equipment. Maximum length: 255
        /// </summary>
        public string? EquipmentNId { get; init; }

        /// <summary>
        /// The Priority of the Work Order.
        /// </summary>
        public int? Priority { get; init; }

        /// <summary>
        /// This is an optional parameter. If it is set to True, the command resets one or more editable
        /// properties of a Work Order and its Work Order Extended, when the property has been modified to
        /// empty.
        /// </summary>
        public bool? ResetProperty { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? WorkMasterNId { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? WorkMasterRevision { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? OrderNId { get; init; }

        /// <summary>
        /// The natural key identifier of the Material Lot. Maximum length: 255
        /// </summary>
        public string? LotNId { get; init; }
    }

    /// <summary>
    /// The result returned by UpdateWorkOrderExtendedV2.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of primary key identifiers of the Work Order Operations that have been added to the Work
        /// Order.
        /// </summary>
        public List<Guid>? WorkOrderOperationIds { get; init; }
    }
}
