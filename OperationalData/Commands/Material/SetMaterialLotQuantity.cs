namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Sets the quantity property of a Material Lot, checking if the Unit of Measure is compatible.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class SetMaterialLotQuantity
    : AppCommandBase<SetMaterialLotQuantity, SetMaterialLotQuantity.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetMaterialLotQuantity(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetMaterialLotQuantity.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Material Lot.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Material Lot.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The quantity of Material Lot. You must either specify both the QuantityValue and the related
        /// UoMNId or leave both properties empty to make the Quantity null.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.QuantityParameterType? Quantity { get; init; }
    }
}
