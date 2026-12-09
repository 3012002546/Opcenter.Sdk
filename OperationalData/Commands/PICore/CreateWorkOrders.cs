namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Creates a set of Work Orders according to the parameters given as input. If a Priority is defined, all
/// Work Orders to be created will inherit this Priority. The following informations will not be propagated
/// from the source Order: Planned Start/End Time, Material, Equipment, Properties.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class CreateWorkOrders
    : AppCommandBase<CreateWorkOrders, CreateWorkOrders.Request, CreateWorkOrders.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateWorkOrders(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateWorkOrders.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="numberOfWorkOrdersToBeCreated">
        /// The number of Work Orders that must be created.
        /// </param>
        public Request(int numberOfWorkOrdersToBeCreated)
        {
            NumberOfWorkOrdersToBeCreated = numberOfWorkOrdersToBeCreated;
        }

        /// <summary>
        /// The natural key identifier of the Order. Maximum length: 255
        /// </summary>
        public string? OrderNId { get; init; }

        /// <summary>
        /// The natural identifier of the Work Master. If specified, the created Work Order inherits the Work
        /// Master structure. Maximum length: 255
        /// </summary>
        public string? WorkMasterNId { get; init; }

        /// <summary>
        /// The revision of the Work Master. If Work Master is specified and this field is empty, the current
        /// revision of the Work Master is used. Maximum length: 128.
        /// </summary>
        public string? WorkMasterRevision { get; init; }

        /// <summary>
        /// The natural identifier of the Work Order Template. If empty, the default Work Order Template is
        /// used. Maximum length: 255
        /// </summary>
        public string? TemplateNId { get; init; }

        /// <summary>
        /// The number of Work Orders that must be created.
        /// </summary>
        public int NumberOfWorkOrdersToBeCreated { get; }

        /// <summary>
        /// The natural identifier of the Material. Maximum length: 255
        /// </summary>
        public string? MaterialNId { get; init; }

        /// <summary>
        /// The revision of the Material. If the Material is specified and this field is empty, the current
        /// revision of the Material is used. Maximum length: 128.
        /// </summary>
        public string? MaterialRevision { get; init; }

        /// <summary>
        /// The quantity of Material in terms of value and Unit of Measure.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.QuantityParameterType? Quantity { get; init; }

        /// <summary>
        /// The planned start time of the Work Orders.
        /// </summary>
        public DateTimeOffset? PlannedStartTime { get; init; }

        /// <summary>
        /// The planned end time of the Work Orders.
        /// </summary>
        public DateTimeOffset? PlannedEndTime { get; init; }

        /// <summary>
        /// The Priority of the Work Order.
        /// </summary>
        public int? Priority { get; init; }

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
        /// The natural key identifier of the Material Lot. Maximum length: 255
        /// </summary>
        public string? LotNId { get; init; }
    }

    /// <summary>
    /// The result returned by CreateWorkOrders.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of primary key identifiers of the Work Orders that have been created.
        /// </summary>
        public List<Guid>? Ids { get; init; }
    }
}
