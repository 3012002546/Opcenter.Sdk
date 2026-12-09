namespace Opcenter.Sdk.OperationalData.Commands.UDM;

/// <summary>
/// Sets the quantity property value of the Work Order. If you set this value to 0, also the quantity values
/// of the Material Requirements are set to 0, due to scaling effect.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public sealed class SetWorkOrderQuantity
    : AppCommandBase<SetWorkOrderQuantity, SetWorkOrderQuantity.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetWorkOrderQuantity(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetWorkOrderQuantity.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Work Order.
        /// </param>
        /// <param name="quantity">
        /// The quantity of final Material to be produced by the Work Order.
        /// </param>
        public Request(Guid id, global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.QuantityParameterType quantity)
        {
            ArgumentNullException.ThrowIfNull(quantity);

            Id = id;
            Quantity = quantity;
        }

        /// <summary>
        /// The primary key identifier of the Work Order.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The quantity of final Material to be produced by the Work Order.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.QuantityParameterType Quantity { get; }
    }
}
