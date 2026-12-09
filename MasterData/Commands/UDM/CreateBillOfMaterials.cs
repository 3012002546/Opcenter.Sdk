using Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.UDM;

/// <summary>
/// Creates a Bill of Materials.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public sealed class CreateBillOfMaterials
    : AppCommandBase<CreateBillOfMaterials, CreateBillOfMaterials.Request, CreateBillOfMaterials.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateBillOfMaterials(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateBillOfMaterials.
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
    }

    /// <summary>
    /// The result returned by CreateBillOfMaterials.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Bill of Materials.
        /// </summary>
        public Guid? BillOfMaterialsId { get; init; }
    }
}
