namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Sets the quantity property of a Material Tracking Unit Aggregate, checking if the Unit of Measure is
/// compatible.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class SetMaterialTrackingUnitAggregateQuantity
    : AppCommandBase<SetMaterialTrackingUnitAggregateQuantity, SetMaterialTrackingUnitAggregateQuantity.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetMaterialTrackingUnitAggregateQuantity(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetMaterialTrackingUnitAggregateQuantity.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Material Tracking Unit Aggregate.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Material Tracking Unit Aggregate.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The quantity of Material associated to the new Material Tracking Unit Aggregate. You must either
        /// specify both the QuantityValue and the related UoMNId or leave both properties empty to make the
        /// Quantity null.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.QuantityParameterType? Quantity { get; init; }
    }
}
