namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Creates a new Work Order specifying which Work Master should be used as basis for Operations, Parameters
/// and Specifications. The command may return the following error codes, during its execution:
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class CreateWorkOrderByWorkMasterV2
    : AppCommandBase<CreateWorkOrderByWorkMasterV2, CreateWorkOrderByWorkMasterV2.Request, CreateWorkOrderByWorkMasterV2.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateWorkOrderByWorkMasterV2(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateWorkOrderByWorkMasterV2.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the Work Order. Maximum length: 255
        /// </param>
        /// <param name="workMasterNId">
        /// The natural identifier of the Work Master. Maximum length: 255
        /// </param>
        public Request(string nId, string workMasterNId)
        {
            ArgumentNullException.ThrowIfNull(nId);
            ArgumentNullException.ThrowIfNull(workMasterNId);

            NId = nId;
            WorkMasterNId = workMasterNId;
        }

        /// <summary>
        /// The natural key identifier of the Work Order. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name assigned to the Work Order. Maximum length: 255.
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
        /// The natural identifier of the Work Master. Maximum length: 255
        /// </summary>
        public string WorkMasterNId { get; }

        /// <summary>
        /// The revision of the Work Master. If empty, the current revision of the Work Master is used.
        /// Maximum length: 128.
        /// </summary>
        public string? WorkMasterRevision { get; init; }

        /// <summary>
        /// The natural identifier of the Material. Maximum length: 255
        /// </summary>
        public string? MaterialNId { get; init; }

        /// <summary>
        /// The revision of the Material. If empty, the current revision of the Material is used. Maximum
        /// length: 128.
        /// </summary>
        public string? MaterialRevision { get; init; }

        /// <summary>
        /// The quantity of Material in terms of value and Unit of Measure.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.QuantityParameterType? Quantity { get; init; }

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
    /// The result returned by CreateWorkOrderByWorkMasterV2.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the Work Order that has been created.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
