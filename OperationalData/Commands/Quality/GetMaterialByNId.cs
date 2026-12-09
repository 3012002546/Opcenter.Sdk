using Opcenter.Sdk.OperationalData.Entitys.Types.Quality_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.Quality;

/// <summary>
/// Fetches the Material by its natural identifier, for displaying the Material Name in the Context
/// Information section of Quality Task Execution user interface.
/// </summary>
[OpcenterApp(OpcenterApps.Quality)]
public sealed class GetMaterialByNId
    : AppCommandBase<GetMaterialByNId, GetMaterialByNId.Request, GetMaterialByNId.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public GetMaterialByNId(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for GetMaterialByNId.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="materialNId">
        /// The natural identifier of the Material. Maximum length: 255
        /// </param>
        public Request(string materialNId)
        {
            ArgumentNullException.ThrowIfNull(materialNId);

            MaterialNId = materialNId;
        }

        /// <summary>
        /// The natural identifier of the Material. Maximum length: 255
        /// </summary>
        public string MaterialNId { get; }

        /// <summary>
        /// The Revision of the Material. If this field is empty, the current revision of the Material is
        /// used. Maximum length: 255
        /// </summary>
        public string? Revision { get; init; }
    }

    /// <summary>
    /// The result returned by GetMaterialByNId.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The Material details such as its Identifier, Name and Revision.
        /// </summary>
        public List<MaterialType>? MaterialList { get; init; }
    }
}
