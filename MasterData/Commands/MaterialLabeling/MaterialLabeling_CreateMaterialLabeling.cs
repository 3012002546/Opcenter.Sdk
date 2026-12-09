namespace Opcenter.Sdk.MasterData.Commands.MaterialLabeling;

/// <summary>
/// Creates a MaterialLabeling facet at the creation of a new Material.
/// </summary>
[OpcenterApp(OpcenterApps.MaterialLabeling)]
public sealed class MaterialLabeling_CreateMaterialLabeling
    : AppCommandBase<MaterialLabeling_CreateMaterialLabeling, MaterialLabeling_CreateMaterialLabeling.Request, MaterialLabeling_CreateMaterialLabeling.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public MaterialLabeling_CreateMaterialLabeling(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for MaterialLabeling_CreateMaterialLabeling.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="materialNId">
        /// The natural key identifier of the Material with which the facet is associated. Maximum length: 255
        /// </param>
        /// <param name="materialRevision">
        /// The revision of the Material. Maximum length: 128.
        /// </param>
        public Request(string materialNId, string materialRevision)
        {
            ArgumentNullException.ThrowIfNull(materialNId);
            ArgumentNullException.ThrowIfNull(materialRevision);

            MaterialNId = materialNId;
            MaterialRevision = materialRevision;
        }

        /// <summary>
        /// The natural key identifier of the Material with which the facet is associated. Maximum length: 255
        /// </summary>
        public string MaterialNId { get; }

        /// <summary>
        /// The revision of the Material. Maximum length: 128.
        /// </summary>
        public string MaterialRevision { get; }
    }

    /// <summary>
    /// The result returned by MaterialLabeling_CreateMaterialLabeling.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the newly created MaterialLabeling facet.
        /// </summary>
        public Guid? MaterialLabelingId { get; init; }
    }
}
