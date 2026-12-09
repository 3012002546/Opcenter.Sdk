namespace Opcenter.Sdk.OperationalData.Commands.UDM;

/// <summary>
/// Create a Work Order.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public sealed class CreateWorkOrder
    : AppCommandBase<CreateWorkOrder, CreateWorkOrder.Request, CreateWorkOrder.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateWorkOrder(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateWorkOrder.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the Work Order. Use the special character "\u0091" to specify the
        /// identifier for the Numbering Pattern eg. "\u0091MyPatternNId". Maximum length: 255
        /// </param>
        public Request(string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
        }

        /// <summary>
        /// The natural key identifier of the Work Order. Use the special character "\u0091" to specify the
        /// identifier for the Numbering Pattern eg. "\u0091MyPatternNId". Maximum length: 255
        /// </summary>
        public string NId { get; }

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
        /// The natural key identifier of the Material. Maximum length: 255
        /// </summary>
        public string? MaterialNId { get; init; }

        /// <summary>
        /// The revision of the Material. Maximum length: 128.
        /// </summary>
        public string? MaterialRevision { get; init; }

        /// <summary>
        /// The quantity of the Work Order.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.QuantityParameterType? Quantity { get; init; }

        /// <summary>
        /// The natural key identifier of the Bill of Materials. Maximum length: 255
        /// </summary>
        public string? BillOfMaterialsNId { get; init; }

        /// <summary>
        /// The revision of the Bill of Materials. Maximum length: 128.
        /// </summary>
        public string? BillOfMaterialsRevision { get; init; }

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
    /// The result returned by CreateWorkOrder.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the Work Order.
        /// </summary>
        public Guid? WorkOrderId { get; init; }
    }
}
