using Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.Material;

/// <summary>
/// Creates a Material Template.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class CreateMaterialTemplate
    : AppCommandBase<CreateMaterialTemplate, CreateMaterialTemplate.Request, CreateMaterialTemplate.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateMaterialTemplate(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateMaterialTemplate.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the Material Template. Maximum length: 255
        /// </param>
        public Request(string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
        }

        /// <summary>
        /// The natural key identifier of the Material Template. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name assigned to the Material Template. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Material Template. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The natural key identifier of the related Unit of Measure. Maximum length: 255
        /// </summary>
        public string? UoMNId { get; init; }

        /// <summary>
        /// Indicates if the Material Template is set as default.
        /// </summary>
        public bool? IsDefault { get; init; }

        /// <summary>
        /// The list of Properties to add.
        /// </summary>
        public List<PropertyParameterTypeCreate>? Properties { get; init; }
    }

    /// <summary>
    /// The result returned by CreateMaterialTemplate.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Material Template.
        /// </summary>
        public Guid? MaterialTemplateId { get; init; }

        /// <summary>
        /// List of the primary key identifiers of the added Material Template Properties.
        /// </summary>
        public List<Guid>? PropertyIds { get; init; }
    }
}
