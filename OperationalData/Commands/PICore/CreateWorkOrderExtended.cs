namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Creates a Work Order and its Work Order Extended. The Planned Start Time property is specific of the Work
/// Order Extended. This command is used by the UI and does not create WO operations.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class CreateWorkOrderExtended
    : AppCommandBase<CreateWorkOrderExtended, CreateWorkOrderExtended.Request, CreateWorkOrderExtended.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateWorkOrderExtended(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateWorkOrderExtended.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural identifier of the Work Order. Maximum length: 255
        /// </param>
        public Request(string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
        }

        /// <summary>
        /// The natural identifier of the Work Order. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name of the Work Order. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Work Order. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The natural identifier of the Work Order Template. If empty, the default Work Order Template is
        /// used. Maximum length: 255
        /// </summary>
        public string? TemplateNId { get; init; }

        /// <summary>
        /// The natural identifier of the Material that is produced by Work Order. Maximum length: 255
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
        /// The planned start time of the Work Order.
        /// </summary>
        public DateTimeOffset? PlannedStartTime { get; init; }

        /// <summary>
        /// The planned end time of the Work Order.
        /// </summary>
        public DateTimeOffset? PlannedEndTime { get; init; }

        /// <summary>
        /// The quantity of Material, in terms of value and Unit of Measure, when the Work Order is going to
        /// be executed.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.QuantityParameterType? ActualQuantity { get; init; }

        /// <summary>
        /// The natural identifier of the Order. Maximum length: 255
        /// </summary>
        public string? OrderNId { get; init; }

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
        /// The natural key identifier of the Material Lot. Maximum length: 255
        /// </summary>
        public string? LotNId { get; init; }
    }

    /// <summary>
    /// The result returned by CreateWorkOrderExtended.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The identifier of the Work Order that has been created.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
