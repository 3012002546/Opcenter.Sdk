namespace Opcenter.Sdk.OperationalData.Commands.WorkInstruction;

/// <summary>
/// Command to create Inspection Order from Bill Of Quality
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class CreateInspectionOrderFromBoQ
    : AppCommandBase<CreateInspectionOrderFromBoQ, CreateInspectionOrderFromBoQ.Request, CreateInspectionOrderFromBoQ.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateInspectionOrderFromBoQ(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateInspectionOrderFromBoQ.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// Natural Identifier associated with the Inspection Order. Maximum length: 255
        /// </param>
        /// <param name="billOfQualityNId">
        /// Natural Identifier for BillOfQuality associated with the Inspection Order. Maximum length: 255
        /// </param>
        /// <param name="billOfQualityRevision">
        /// Revision of the BillOfQuality associated with the Inspection Order. Maximum length: 255
        /// </param>
        /// <param name="manufacturingEquipments">
        /// List of Equipments associated with Inspection Order.
        /// </param>
        /// <param name="materials">
        /// List of Materials associated with Inspection Order.
        /// </param>
        public Request(
            string nId,
            string billOfQualityNId,
            string billOfQualityRevision,
            List<string> manufacturingEquipments,
            List<Opcenter.Sdk.MasterData.Entitys.Types.CHR_MS.Contracts.Material> materials)
        {
            ArgumentNullException.ThrowIfNull(nId);
            ArgumentNullException.ThrowIfNull(billOfQualityNId);
            ArgumentNullException.ThrowIfNull(billOfQualityRevision);
            ArgumentNullException.ThrowIfNull(manufacturingEquipments);
            ArgumentNullException.ThrowIfNull(materials);

            NId = nId;
            BillOfQualityNId = billOfQualityNId;
            BillOfQualityRevision = billOfQualityRevision;
            ManufacturingEquipments = manufacturingEquipments;
            Materials = materials;
        }

        /// <summary>
        /// Natural Identifier associated with the Inspection Order. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// Name associated with the Inspection Order. Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Description associated with the Inspection Order. Maximum length: 255
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// Natural Identifier for BillOfQuality associated with the Inspection Order. Maximum length: 255
        /// </summary>
        public string BillOfQualityNId { get; }

        /// <summary>
        /// Revision of the BillOfQuality associated with the Inspection Order. Maximum length: 255
        /// </summary>
        public string BillOfQualityRevision { get; }

        /// <summary>
        /// Status of the Inspection Order. Maximum length: 255
        /// </summary>
        public string? Status { get; init; }

        /// <summary>
        /// Natural Identifier for MTU Material. Maximum length: 255
        /// </summary>
        public string? MTUMaterial { get; init; }

        /// <summary>
        /// MTU code associated with Inspection Order. Maximum length: 255
        /// </summary>
        public string? MTUCode { get; init; }

        /// <summary>
        /// List of Equipments associated with Inspection Order.
        /// </summary>
        public List<string> ManufacturingEquipments { get; }

        /// <summary>
        /// List of Materials associated with Inspection Order.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.CHR_MS.Contracts.Material> Materials { get; }
    }

    /// <summary>
    /// The result returned by CreateInspectionOrderFromBoQ.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// Identifier of Inspection Order.
        /// </summary>
        public Guid? Id { get; init; }

        /// <summary>
        /// Identifier of Inspection Order Operations.
        /// </summary>
        public List<Guid>? InspectionOrderOperationIds { get; init; }

        /// <summary>
        /// Identifiers of Characteristic Representation containers.
        /// </summary>
        public List<Guid>? CharacteristicRepresentationContainerIds { get; init; }

        /// <summary>
        /// Identifiers of not associated Inspection Operations with Inspection Order.
        /// </summary>
        public List<Guid>? NotAssociatedInspectionOperationIds { get; init; }
    }
}
