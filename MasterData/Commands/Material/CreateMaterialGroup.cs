namespace Opcenter.Sdk.MasterData.Commands.Material;

/// <summary>
/// Creates a Material Group.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class CreateMaterialGroup
    : AppCommandBase<CreateMaterialGroup, CreateMaterialGroup.Request, CreateMaterialGroup.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateMaterialGroup(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateMaterialGroup.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the Material Group. Maximum length: 255
        /// </param>
        public Request(string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
        }

        /// <summary>
        /// The natural key identifier of the Material Group. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name assigned to the Material Group. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Material Group. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }
    }

    /// <summary>
    /// The result returned by CreateMaterialGroup.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Material Group.
        /// </summary>
        public Guid? MaterialGroupId { get; init; }
    }
}
