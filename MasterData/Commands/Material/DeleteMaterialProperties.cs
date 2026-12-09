namespace Opcenter.Sdk.MasterData.Commands.Material;

/// <summary>
/// Deletes Material Properties from a Material.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class DeleteMaterialProperties
    : AppCommandBase<DeleteMaterialProperties, DeleteMaterialProperties.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteMaterialProperties(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteMaterialProperties.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="materialId">
        /// The primary key identifier of the Material.
        /// </param>
        /// <param name="propertyIds">
        /// List of primary key identifiers of the properties to delete from Material.
        /// </param>
        public Request(Guid materialId, List<Guid> propertyIds)
        {
            ArgumentNullException.ThrowIfNull(propertyIds);

            MaterialId = materialId;
            PropertyIds = propertyIds;
        }

        /// <summary>
        /// The primary key identifier of the Material.
        /// </summary>
        public Guid MaterialId { get; }

        /// <summary>
        /// List of primary key identifiers of the properties to delete from Material.
        /// </summary>
        public List<Guid> PropertyIds { get; }
    }
}
