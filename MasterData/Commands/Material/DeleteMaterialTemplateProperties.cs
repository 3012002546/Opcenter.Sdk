namespace Opcenter.Sdk.MasterData.Commands.Material;

/// <summary>
/// Deletes Material Template Properties from a Material Template.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class DeleteMaterialTemplateProperties
    : AppCommandBase<DeleteMaterialTemplateProperties, DeleteMaterialTemplateProperties.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteMaterialTemplateProperties(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteMaterialTemplateProperties.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="materialTemplateId">
        /// The primary key identifier of the Material Template.
        /// </param>
        /// <param name="propertyIds">
        /// List of primary key identifiers of the properties to delete from Material Template.
        /// </param>
        public Request(Guid materialTemplateId, List<Guid> propertyIds)
        {
            ArgumentNullException.ThrowIfNull(propertyIds);

            MaterialTemplateId = materialTemplateId;
            PropertyIds = propertyIds;
        }

        /// <summary>
        /// The primary key identifier of the Material Template.
        /// </summary>
        public Guid MaterialTemplateId { get; }

        /// <summary>
        /// List of primary key identifiers of the properties to delete from Material Template.
        /// </summary>
        public List<Guid> PropertyIds { get; }
    }
}
