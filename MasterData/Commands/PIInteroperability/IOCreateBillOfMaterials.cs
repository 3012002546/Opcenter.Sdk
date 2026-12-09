using Opcenter.Sdk.MasterData.Entitys.Types.UDM_MS.Contracts;
using Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.PIInteroperability;

/// <summary>
/// Creates a new Bill of Materials with Bill of Material Items and assigns to it a list of Segregation Tags.
/// If you call the Command with the same NId and Revision the Command deletes the old ones and creates again
/// the Entity with the new data. If TemplateNId is null or empty, the Command uses the BoM Template marked as
/// Default. If MaterialRevision is null or empty when this Entity will be used at runtime, the system will
/// search for the Current Revision of the Material in that moment.
/// </summary>
[OpcenterApp(OpcenterApps.PIInteroperability)]
public sealed class IOCreateBillOfMaterials
    : AppCommandBase<IOCreateBillOfMaterials, IOCreateBillOfMaterials.Request, IOCreateBillOfMaterials.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public IOCreateBillOfMaterials(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for IOCreateBillOfMaterials.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the Bill of Materials. Maximum length: 255
        /// </param>
        /// <param name="revision">
        /// The revision of the Bill of Materials. Maximum length: 128.
        /// </param>
        /// <param name="referenceQuantity">
        /// The reference quantity of the Bill of Materials.
        /// </param>
        public Request(
            string nId,
            string revision,
            Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.QuantityParameterType referenceQuantity)
        {
            ArgumentNullException.ThrowIfNull(nId);
            ArgumentNullException.ThrowIfNull(revision);
            ArgumentNullException.ThrowIfNull(referenceQuantity);

            NId = nId;
            Revision = revision;
            ReferenceQuantity = referenceQuantity;
        }

        /// <summary>
        /// The natural key identifier of the Bill of Materials. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name assigned to the Bill of Materials. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Bill of Materials. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The natural key identifier of the Bill of Materials Template. Maximum length: 255
        /// </summary>
        public string? TemplateNId { get; init; }

        /// <summary>
        /// The revision of the Bill of Materials. Maximum length: 128.
        /// </summary>
        public string Revision { get; }

        /// <summary>
        /// The reference quantity of the Bill of Materials.
        /// </summary>
        public QuantityParameterType ReferenceQuantity { get; }

        /// <summary>
        /// The list of the Names of the Segregation Tags to be assigned to the Material.
        /// </summary>
        public List<string>? SegregationTags { get; init; }

        /// <summary>
        /// List of the Bill of Materials Items to be added to the Bill of Materials.
        /// </summary>
        public List<ReferenceBillOfMaterialsItemParameterType>? BillOfMaterialsItems { get; init; }

        /// <summary>
        /// This property is not used by the command and it is meant for integration purpose Maximum length:
        /// Max
        /// </summary>
        public string? Bag { get; init; }

        /// <summary>
        /// The natural identifier of the Material Group associated to the Bill of Materials Maximum length:
        /// 255
        /// </summary>
        public string? MaterialGroupNId { get; init; }

        /// <summary>
        /// The natural identifier of the Material associated to the Bill of Materials Maximum length: 255
        /// </summary>
        public string? MaterialNId { get; init; }

        /// <summary>
        /// The Material revision. An empty field implies the use of the current revision of the Material.
        /// Maximum length: 128.
        /// </summary>
        public string? MaterialRevision { get; init; }
    }

    /// <summary>
    /// The result returned by IOCreateBillOfMaterials.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Bill of Materials.
        /// </summary>
        public Guid? BillOfMaterialsId { get; init; }

        /// <summary>
        /// The natural key identifier of the Bill of Materials. Maximum length: 255
        /// </summary>
        public string? BillOfMaterialsNId { get; init; }

        /// <summary>
        /// - Maximum length: 128.
        /// </summary>
        public string? BillOfMaterialsRevision { get; init; }
    }
}
