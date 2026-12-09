namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Deletes Material Lot Template Properties from a Material Lot Template.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class DeleteMaterialLotTemplateProperties
    : AppCommandBase<DeleteMaterialLotTemplateProperties, DeleteMaterialLotTemplateProperties.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteMaterialLotTemplateProperties(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteMaterialLotTemplateProperties.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="materialLotTemplateId">
        /// The primary key identifier of the Material Lot Template.
        /// </param>
        /// <param name="propertyIds">
        /// List of primary key identifiers of the properties to delete from Material Lot Template.
        /// </param>
        public Request(Guid materialLotTemplateId, List<Guid> propertyIds)
        {
            ArgumentNullException.ThrowIfNull(propertyIds);

            MaterialLotTemplateId = materialLotTemplateId;
            PropertyIds = propertyIds;
        }

        /// <summary>
        /// The primary key identifier of the Material Lot Template.
        /// </summary>
        public Guid MaterialLotTemplateId { get; }

        /// <summary>
        /// List of primary key identifiers of the properties to delete from Material Lot Template.
        /// </summary>
        public List<Guid> PropertyIds { get; }
    }
}
