namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Marks for cleaning Material Tracking Units.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class MarkForCleaningMaterialTrackingUnits
    : AppCommandBase<MarkForCleaningMaterialTrackingUnits, MarkForCleaningMaterialTrackingUnits.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public MarkForCleaningMaterialTrackingUnits(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for MarkForCleaningMaterialTrackingUnits.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="materialTrackingUnitIds">
        /// List of primary key identifiers of the Material Tracking Unit.
        /// </param>
        public Request(List<Guid> materialTrackingUnitIds)
        {
            ArgumentNullException.ThrowIfNull(materialTrackingUnitIds);

            MaterialTrackingUnitIds = materialTrackingUnitIds;
        }

        /// <summary>
        /// List of primary key identifiers of the Material Tracking Unit.
        /// </summary>
        public List<Guid> MaterialTrackingUnitIds { get; }
    }
}
