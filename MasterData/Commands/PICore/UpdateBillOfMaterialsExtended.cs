namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Updates the Material, to be produced, associated to a BoM. The first time a Material is associated to a
/// specific BoM, a new instance of a BillOfMaterialsExtended entity is created.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class UpdateBillOfMaterialsExtended
    : AppCommandBase<UpdateBillOfMaterialsExtended, UpdateBillOfMaterialsExtended.Request, UpdateBillOfMaterialsExtended.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateBillOfMaterialsExtended(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateBillOfMaterialsExtended.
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
    /// The result returned by UpdateBillOfMaterialsExtended.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The identifier of the BillOfMaterials extended entity that has either been created or updated.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
