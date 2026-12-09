namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Removes the association between Material Tracking Units and a Material Lot.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class DisassociateMaterialTrackingUnitsFromMaterialLot
    : AppCommandBase<DisassociateMaterialTrackingUnitsFromMaterialLot, DisassociateMaterialTrackingUnitsFromMaterialLot.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DisassociateMaterialTrackingUnitsFromMaterialLot(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DisassociateMaterialTrackingUnitsFromMaterialLot.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="materialLotId">
        /// The primary key identifier of the Material Lot.
        /// </param>
        /// <param name="materialTrackingUnitIds">
        /// List of primary key identifiers of the Material Tracking Unit.
        /// </param>
        public Request(Guid materialLotId, List<Guid> materialTrackingUnitIds)
        {
            ArgumentNullException.ThrowIfNull(materialTrackingUnitIds);

            MaterialLotId = materialLotId;
            MaterialTrackingUnitIds = materialTrackingUnitIds;
        }

        /// <summary>
        /// The primary key identifier of the Material Lot.
        /// </summary>
        public Guid MaterialLotId { get; }

        /// <summary>
        /// List of primary key identifiers of the Material Tracking Unit.
        /// </summary>
        public List<Guid> MaterialTrackingUnitIds { get; }
    }
}
