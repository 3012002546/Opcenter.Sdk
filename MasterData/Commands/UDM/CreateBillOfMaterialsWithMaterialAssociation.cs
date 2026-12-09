using Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.UDM;

/// <summary>
/// Calls the CreateBillOfMaterialsWithMaterialAssociation public command in the UDM App.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public sealed class CreateBillOfMaterialsWithMaterialAssociation
    : AppCommandBase<CreateBillOfMaterialsWithMaterialAssociation, CreateBillOfMaterialsWithMaterialAssociation.Request, CreateBillOfMaterialsWithMaterialAssociation.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateBillOfMaterialsWithMaterialAssociation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateBillOfMaterialsWithMaterialAssociation.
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
        /// The natural identifier of the Material Group the Material belongs to. Maximum length: 255
        /// </summary>
        public string? MaterialGroupNId { get; init; }

        /// <summary>
        /// The natural identifier of the Material. Maximum length: 255
        /// </summary>
        public string? MaterialNId { get; init; }

        /// <summary>
        /// The Material revision. An empty field implies the use of the current revision of the Material.
        /// Maximum length: 128.
        /// </summary>
        public string? MaterialRevision { get; init; }
    }

    /// <summary>
    /// The result returned by CreateBillOfMaterialsWithMaterialAssociation.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Bill of Materials.
        /// </summary>
        public Guid? BillOfMaterialsId { get; init; }
    }
}
