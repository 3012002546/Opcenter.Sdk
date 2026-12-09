using Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.UDM;

/// <summary>
/// Sets the Quantity of a Bill of Materials.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public sealed class SetBillOfMaterialsQuantity
    : AppCommandBase<SetBillOfMaterialsQuantity, SetBillOfMaterialsQuantity.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetBillOfMaterialsQuantity(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetBillOfMaterialsQuantity.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Bill of Materials.
        /// </param>
        /// <param name="quantity">
        /// The new quantity of the Bill of Materials.
        /// </param>
        public Request(Guid id, QuantityParameterType quantity)
        {
            ArgumentNullException.ThrowIfNull(quantity);

            Id = id;
            Quantity = quantity;
        }

        /// <summary>
        /// The primary key identifier of the Bill of Materials.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The new quantity of the Bill of Materials.
        /// </summary>
        public QuantityParameterType Quantity { get; }
    }
}
