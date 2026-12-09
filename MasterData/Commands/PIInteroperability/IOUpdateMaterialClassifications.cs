using Opcenter.Sdk.MasterData.Entitys.Types.PIMaterial_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.PIInteroperability;

/// <summary>
/// Updates Material creating Material Groups and Material Properties and Attributes
/// </summary>
[OpcenterApp(OpcenterApps.PIInteroperability)]
public sealed class IOUpdateMaterialClassifications
    : AppCommandBase<IOUpdateMaterialClassifications, IOUpdateMaterialClassifications.Request, IOUpdateMaterialClassifications.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public IOUpdateMaterialClassifications(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for IOUpdateMaterialClassifications.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="materialNId">
        /// The natural identifier of the Material Maximum length: 255
        /// </param>
        /// <param name="materialRevision">
        /// The Material Revision Maximum length: 128.
        /// </param>
        public Request(string materialNId, string materialRevision)
        {
            ArgumentNullException.ThrowIfNull(materialNId);
            ArgumentNullException.ThrowIfNull(materialRevision);

            MaterialNId = materialNId;
            MaterialRevision = materialRevision;
        }

        /// <summary>
        /// The natural identifier of the Material Maximum length: 255
        /// </summary>
        public string MaterialNId { get; }

        /// <summary>
        /// The Material Properties list associated to the Material
        /// </summary>
        public List<MaterialPropertyExtendedType>? MaterialProperties { get; init; }

        /// <summary>
        /// Additional information on the Material. This property is not used by the command and it is meant
        /// for integration purposes. In case a post action is implemented on this command, this additional
        /// information is passed in input to the post action. Maximum length: Max
        /// </summary>
        public string? Bag { get; init; }

        /// <summary>
        /// The Material Revision Maximum length: 128.
        /// </summary>
        public string MaterialRevision { get; }

        /// <summary>
        /// The natural identifiers of the Material Group list. They represent the Material Classification
        /// names coming from ERP
        /// </summary>
        public List<string>? MaterialGroupNIds { get; init; }
    }

    /// <summary>
    /// The result returned by IOUpdateMaterialClassifications.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The natural identifier of the input Material Maximum length: 255
        /// </summary>
        public string? MaterialNId { get; init; }

        /// <summary>
        /// The input Material Revision Maximum length: 255
        /// </summary>
        public string? MaterialRevision { get; init; }
    }
}
