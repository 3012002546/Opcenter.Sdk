namespace Opcenter.Sdk.MasterData.Commands.UDM;

/// <summary>
/// Associates a Bill of Materials Item to a Material revision.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public sealed class AssociateBillOfMaterialsItemWithMaterial
    : AppCommandBase<AssociateBillOfMaterialsItemWithMaterial, AssociateBillOfMaterialsItemWithMaterial.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AssociateBillOfMaterialsItemWithMaterial(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AssociateBillOfMaterialsItemWithMaterial.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Bill of Materials Item.
        /// </param>
        /// <param name="materialNId">
        /// The natural key identifier of the Material. Maximum length: 255
        /// </param>
        public Request(Guid id, string materialNId)
        {
            ArgumentNullException.ThrowIfNull(materialNId);

            Id = id;
            MaterialNId = materialNId;
        }

        /// <summary>
        /// The primary key identifier of the Bill of Materials Item.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The natural key identifier of the Material. Maximum length: 255
        /// </summary>
        public string MaterialNId { get; }

        /// <summary>
        /// The revision of the Material. Maximum length: 128.
        /// </summary>
        public string? MaterialRevision { get; init; }
    }
}
