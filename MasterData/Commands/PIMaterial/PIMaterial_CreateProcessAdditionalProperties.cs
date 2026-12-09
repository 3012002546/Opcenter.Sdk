namespace Opcenter.Sdk.MasterData.Commands.PIMaterial;

/// <summary>
/// Creates extended process Properties (if none exists) for the given Material by adding the
/// ProcessAdditionalProperties Facet. The command performs a check on the Material. If the given Material NId
/// and Revision do not exist. error 12000 is returned.
/// </summary>
[OpcenterApp(OpcenterApps.PIMaterial)]
public sealed class PIMaterial_CreateProcessAdditionalProperties
    : AppCommandBase<PIMaterial_CreateProcessAdditionalProperties, PIMaterial_CreateProcessAdditionalProperties.Request, PIMaterial_CreateProcessAdditionalProperties.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public PIMaterial_CreateProcessAdditionalProperties(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for PIMaterial_CreateProcessAdditionalProperties.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="materialNId">
        /// The natural key identifier of the Material. Maximum length: 255
        /// </param>
        /// <param name="materialRevision">
        /// The Revision of the Material. Maximum length: 128.
        /// </param>
        public Request(string materialNId, string materialRevision)
        {
            ArgumentNullException.ThrowIfNull(materialNId);
            ArgumentNullException.ThrowIfNull(materialRevision);

            MaterialNId = materialNId;
            MaterialRevision = materialRevision;
        }

        /// <summary>
        /// The natural key identifier of the Material. Maximum length: 255
        /// </summary>
        public string MaterialNId { get; }

        /// <summary>
        /// The Revision of the Material. Maximum length: 128.
        /// </summary>
        public string MaterialRevision { get; }
    }

    /// <summary>
    /// The result returned by PIMaterial_CreateProcessAdditionalProperties.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the Facet, created by this command, representing the additional
        /// Properties of the given Material.
        /// </summary>
        public Guid? ProcessAdditionalPropertiesId { get; init; }
    }
}
