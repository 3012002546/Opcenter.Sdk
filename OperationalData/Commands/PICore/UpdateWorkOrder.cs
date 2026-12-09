using Opcenter.Sdk.OperationalData.Entitys.Types.UDM_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Updates one or more properties of a Work Order.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class UpdateWorkOrder
    : AppCommandBase<UpdateWorkOrder, UpdateWorkOrder.Request, UpdateWorkOrder.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateWorkOrder(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateWorkOrder.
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
        /// The natural key identifier of the Work Order Template. Maximum length: 255
        /// </summary>
        public string? TemplateNId { get; init; }

        /// <summary>
        /// The name assigned to the Work Order. Use the special character "\u0091" to specify the identifier
        /// for the Numbering Pattern eg. "\u0091MyPatternName". Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Work Order. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The natural key identifier of the status of the Work Order. Maximum length: 255
        /// </summary>
        public string? StatusNId { get; init; }

        /// <summary>
        /// The natural key identifier of the State Machine to which the Status of the Work Order belongs.
        /// Maximum length: 255
        /// </summary>
        public string? StateMachineNId { get; init; }

        /// <summary>
        /// The natural key identifier of the Work Order Material. Maximum length: 255
        /// </summary>
        public string? MaterialNId { get; init; }

        /// <summary>
        /// The revision of the Material associated to the Work Order. Maximum length: 128.
        /// </summary>
        public string? MaterialRevision { get; init; }

        /// <summary>
        /// The quantity of the Work Order.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.QuantityParameterType? Quantity { get; init; }

        /// <summary>
        /// The natural key identifier of the Bill of Materials associated to the Work Order. Maximum length:
        /// 255
        /// </summary>
        public string? BillOfMaterialsNId { get; init; }

        /// <summary>
        /// The revision of the Bill of Materials associated to the Work Order. Maximum length: 128.
        /// </summary>
        public string? BillOfMaterialsRevision { get; init; }

        /// <summary>
        /// The Work Order Operations to be added.
        /// </summary>
        public List<ReferenceWorkOrderOperationParameterType>? WorkOrderOperations { get; init; }

        /// <summary>
        /// The natural key identifier of the Equipment. Maximum length: 255
        /// </summary>
        public string? EquipmentNId { get; init; }

        /// <summary>
        /// The natural key identifier of the Material Lot. Maximum length: 255
        /// </summary>
        public string? LotNId { get; init; }
    }

    /// <summary>
    /// The result returned by UpdateWorkOrder.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of primary key identifiers of the Work Order Operation.
        /// </summary>
        public List<Guid>? WorkOrderOperationIds { get; init; }
    }
}
