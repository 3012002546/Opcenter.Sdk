namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Marks a list of Material Lots for cleaning. The command also searches for any Material Tracking Unit
/// associated with any of the provided Material Lot, and calls the MarkForCleaningMaterialTrackingUnits
/// command upon them.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class MarkForCleaningMaterialLots
    : AppCommandBase<MarkForCleaningMaterialLots, MarkForCleaningMaterialLots.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public MarkForCleaningMaterialLots(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for MarkForCleaningMaterialLots.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="materialLotIds">
        /// List of primary key identifiers of the Material Lots.
        /// </param>
        public Request(List<Guid> materialLotIds)
        {
            ArgumentNullException.ThrowIfNull(materialLotIds);

            MaterialLotIds = materialLotIds;
        }

        /// <summary>
        /// List of primary key identifiers of the Material Lots.
        /// </summary>
        public List<Guid> MaterialLotIds { get; }
    }
}
