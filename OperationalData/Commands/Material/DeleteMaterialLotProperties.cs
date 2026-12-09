namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Deletes MaterialLot Properties from a MaterialLot.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class DeleteMaterialLotProperties
    : AppCommandBase<DeleteMaterialLotProperties, DeleteMaterialLotProperties.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteMaterialLotProperties(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteMaterialLotProperties.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="materialLotId">
        /// The primary key identifier of the MaterialLot.
        /// </param>
        /// <param name="propertyIds">
        /// List of primary key identifiers of the properties to delete from MaterialLot.
        /// </param>
        public Request(Guid materialLotId, List<Guid> propertyIds)
        {
            ArgumentNullException.ThrowIfNull(propertyIds);

            MaterialLotId = materialLotId;
            PropertyIds = propertyIds;
        }

        /// <summary>
        /// The primary key identifier of the MaterialLot.
        /// </summary>
        public Guid MaterialLotId { get; }

        /// <summary>
        /// List of primary key identifiers of the properties to delete from MaterialLot.
        /// </summary>
        public List<Guid> PropertyIds { get; }
    }
}
