namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Creates a BillOfMaterialExtended Entity associating the Material, that is to be produced, to the BoM.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class CreateBillOfMaterialsExtended
    : AppCommandBase<CreateBillOfMaterialsExtended, CreateBillOfMaterialsExtended.Request, CreateBillOfMaterialsExtended.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateBillOfMaterialsExtended(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateBillOfMaterialsExtended.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="boMId">
        /// The identifier of the Bill of Materials.
        /// </param>
        public Request(Guid boMId)
        {
            BoMId = boMId;
        }

        /// <summary>
        /// The identifier of the Bill of Materials.
        /// </summary>
        public Guid BoMId { get; }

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
    /// The result returned by CreateBillOfMaterialsExtended.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The identifier of the newly created BillOfMaterials extended entity.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
