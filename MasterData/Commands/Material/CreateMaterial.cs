using Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.Material;

/// <summary>
/// Creates a Material.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class CreateMaterial
    : AppCommandBase<CreateMaterial, CreateMaterial.Request, CreateMaterial.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateMaterial(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateMaterial.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the Material. Maximum length: 255
        /// </param>
        /// <param name="revision">
        /// The revision of the Material. Maximum length: 128.
        /// </param>
        public Request(string nId, string revision)
        {
            ArgumentNullException.ThrowIfNull(nId);
            ArgumentNullException.ThrowIfNull(revision);

            NId = nId;
            Revision = revision;
        }

        /// <summary>
        /// The unique identifier of the Material. Maximum length: 384
        /// </summary>
        public string? UId { get; init; }

        /// <summary>
        /// The natural key identifier of the Material. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The revision of the Material. Maximum length: 128.
        /// </summary>
        public string Revision { get; }

        /// <summary>
        /// The name assigned to the Material Template. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Material Template. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The natural key identifier of the Material Template. Maximum length: 255
        /// </summary>
        public string? TemplateNId { get; init; }

        /// <summary>
        /// The natural key identifier of the related Unit of Measure. Maximum length: 255
        /// </summary>
        public string? UoMNId { get; init; }

        /// <summary>
        /// Indicates if use the default Material Template or not to use a template.
        /// </summary>
        public bool? UseDefault { get; init; }

        /// <summary>
        /// The list of Properties to add.
        /// </summary>
        public List<PropertyParameterTypeCreate>? Properties { get; init; }
    }

    /// <summary>
    /// The result returned by CreateMaterial.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Material.
        /// </summary>
        public Guid? MaterialId { get; init; }

        /// <summary>
        /// List of the primary key identifiers of the added Material Properties.
        /// </summary>
        public List<Guid>? PropertyIds { get; init; }
    }
}
