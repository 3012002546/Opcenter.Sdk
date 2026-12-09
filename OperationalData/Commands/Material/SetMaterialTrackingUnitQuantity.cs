namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Sets the quantity property of a Material Tracking Unit, checking if the Unit of Measure is compatible with
/// the previous Unit of Measure.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class SetMaterialTrackingUnitQuantity
    : AppCommandBase<SetMaterialTrackingUnitQuantity, SetMaterialTrackingUnitQuantity.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetMaterialTrackingUnitQuantity(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetMaterialTrackingUnitQuantity.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Material Tracking Unit.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Material Tracking Unit.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The quantity of Material associated to the Material Tracking Unit. You must either specify both
        /// the QuantityValue and the related UoMNId or leave both properties empty to make the Quantity null.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.QuantityParameterType? Quantity { get; init; }
    }
}
