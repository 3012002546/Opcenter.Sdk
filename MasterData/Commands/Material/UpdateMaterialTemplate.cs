namespace Opcenter.Sdk.MasterData.Commands.Material;

/// <summary>
/// Updates a Material Template.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class UpdateMaterialTemplate
    : AppCommandBase<UpdateMaterialTemplate, UpdateMaterialTemplate.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateMaterialTemplate(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateMaterialTemplate.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Material Template to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Material Template to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The name to be assigned to the Material Template. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Material Template. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The natural key identifier of the Unit of Measure related to the Material Template. Maximum
        /// length: 255
        /// </summary>
        public string? UoMNId { get; init; }
    }
}
