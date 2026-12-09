namespace Opcenter.Sdk.OperationalData.Commands.MaterialLabeling;

/// <summary>
/// Triggers the MTUAPrintingRequested Event, passing the MTUA Id.
/// </summary>
[OpcenterApp(OpcenterApps.MaterialLabeling)]
public sealed class MaterialLabeling_TriggerMTUAPrintingRequest
    : AppCommandBase<MaterialLabeling_TriggerMTUAPrintingRequest, MaterialLabeling_TriggerMTUAPrintingRequest.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public MaterialLabeling_TriggerMTUAPrintingRequest(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for MaterialLabeling_TriggerMTUAPrintingRequest.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="mtuAggregateID">
        /// The unique identifier of the Material Tracking Unit Aggregate.
        /// </param>
        /// <param name="printer">
        /// The natural identifier of the Printer defined for the Material Tracking Unit Aggregate. Maximum
        /// length: 255
        /// </param>
        public Request(Guid mtuAggregateID, string printer)
        {
            ArgumentNullException.ThrowIfNull(printer);

            MtuAggregateID = mtuAggregateID;
            Printer = printer;
        }

        /// <summary>
        /// The unique identifier of the Material Tracking Unit Aggregate.
        /// </summary>
        public Guid MtuAggregateID { get; }

        /// <summary>
        /// The natural identifier of the piece of equipment of the Material Tracking Unit Aggregate. Maximum
        /// length: 255
        /// </summary>
        public string? EquipmentNId { get; init; }

        /// <summary>
        /// The Quantity value of the Material Tracking Unit Aggregate.
        /// </summary>
        public decimal? Quantity { get; init; }

        /// <summary>
        /// The Unit Of Measure value of the Material Tracking Unit Aggregate. Maximum length: 255
        /// </summary>
        public string? UoM { get; init; }

        /// <summary>
        /// The natural identifier of the Printer defined for the Material Tracking Unit Aggregate. Maximum
        /// length: 255
        /// </summary>
        public string Printer { get; }
    }
}
