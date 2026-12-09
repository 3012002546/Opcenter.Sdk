using Opcenter.Sdk.MasterData.Entitys.Types.PIMaterial_MS.Contracts;
using Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.PIInteroperability;

/// <summary>
/// Creates a new Material and assigns it a list of Segretion Tags
/// </summary>
[OpcenterApp(OpcenterApps.PIInteroperability)]
public sealed class IOCreateMaterial
    : AppCommandBase<IOCreateMaterial, IOCreateMaterial.Request, IOCreateMaterial.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public IOCreateMaterial(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for IOCreateMaterial.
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
        /// The name assigned to the Material. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Material. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The natural key identifier of the Material Template. Maximum length: 255
        /// </summary>
        public string? TemplateNId { get; init; }

        /// <summary>
        /// The natural key identifier of the Unit of Measure used to express the Material. Maximum length:
        /// 255
        /// </summary>
        public string? UoMNId { get; init; }

        /// <summary>
        /// TRUE to use the default Material Template as a basis for the creation of the Material. FALSE
        /// otherwise.
        /// </summary>
        public bool? UseDefault { get; init; }

        /// <summary>
        /// The list of Properties to be added to the Material.
        /// </summary>
        public List<PropertyParameterTypeCreate>? Properties { get; init; }

        /// <summary>
        /// The list of the Names of the Segregation Tags to be assigned to the Material.
        /// </summary>
        public List<string>? SegregationTags { get; init; }

        /// <summary>
        /// Additional information on the Material. This property is not used by the command and it is meant
        /// for integration purpose. In case a post action is implemented on this command, this additional
        /// information is passed in input to the post action. Maximum length: Max
        /// </summary>
        public string? Bag { get; init; }

        /// <summary>
        /// The previous Revision of the Material to be used as the basis for the creation of the new
        /// Revision.. Maximum length: 128.
        /// </summary>
        public string? PreviousRevision { get; init; }

        /// <summary>
        /// TRUE if the Material Revision must be set as current. FALSE otherwise.
        /// </summary>
        public bool? IsCurrent { get; init; }

        /// <summary>
        /// The list of Production Versions to be added to the Material.
        /// </summary>
        public List<MaterialPropertyExtendedType>? ProductionVersions { get; init; }
    }

    /// <summary>
    /// The result returned by IOCreateMaterial.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Material.
        /// </summary>
        public Guid? MaterialId { get; init; }

        /// <summary>
        /// List of the primary key identifiers of the Material Properties added to the Material.
        /// </summary>
        public List<Guid>? PropertyIds { get; init; }
    }
}
