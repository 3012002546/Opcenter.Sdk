namespace Opcenter.Sdk.OperationalData.Commands.PIMaterial;

/// <summary>
/// Wraps the Command MoveMTUsToMTUAggregate with mandatory Parameters in order to:
/// </summary>
[OpcenterApp(OpcenterApps.PIMaterial)]
public sealed class PIMaterial_CallMoveMTUsToMTUAggregate
    : AppCommandBase<PIMaterial_CallMoveMTUsToMTUAggregate, PIMaterial_CallMoveMTUsToMTUAggregate.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public PIMaterial_CallMoveMTUsToMTUAggregate(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for PIMaterial_CallMoveMTUsToMTUAggregate.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="materialTrackingUnitNId">
        /// The NId of the Material Tracking Unit that we want to move. Maximum length: 255
        /// </param>
        /// <param name="materialTrackingUnitAggregateNId">
        /// The NId of the Material Tracking Unit Aggregate that we want to move the Material Tracking Unit
        /// into. Maximum length: 255
        /// </param>
        public Request(string materialTrackingUnitNId, string materialTrackingUnitAggregateNId)
        {
            ArgumentNullException.ThrowIfNull(materialTrackingUnitNId);
            ArgumentNullException.ThrowIfNull(materialTrackingUnitAggregateNId);

            MaterialTrackingUnitNId = materialTrackingUnitNId;
            MaterialTrackingUnitAggregateNId = materialTrackingUnitAggregateNId;
        }

        /// <summary>
        /// The NId of the Material Tracking Unit that we want to move. Maximum length: 255
        /// </summary>
        public string MaterialTrackingUnitNId { get; }

        /// <summary>
        /// The NId of the Material Tracking Unit Aggregate that we want to move the Material Tracking Unit
        /// into. Maximum length: 255
        /// </summary>
        public string MaterialTrackingUnitAggregateNId { get; }
    }
}
