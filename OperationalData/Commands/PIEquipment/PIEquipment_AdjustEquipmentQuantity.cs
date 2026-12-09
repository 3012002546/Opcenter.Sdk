namespace Opcenter.Sdk.OperationalData.Commands.PIEquipment;

/// <summary>
/// Updates the Quantity stored in the Equipment. Checks if :
/// </summary>
[OpcenterApp(OpcenterApps.PIEquipment)]
public sealed class PIEquipment_AdjustEquipmentQuantity
    : AppCommandBase<PIEquipment_AdjustEquipmentQuantity, PIEquipment_AdjustEquipmentQuantity.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public PIEquipment_AdjustEquipmentQuantity(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for PIEquipment_AdjustEquipmentQuantity.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Equipment.
        /// </param>
        /// <param name="quantity">
        /// The quantity that is stored in the equipment.
        /// </param>
        public Request(Guid id, decimal quantity)
        {
            Id = id;
            Quantity = quantity;
        }

        /// <summary>
        /// The Opcenter IdFlag0 input field.
        /// </summary>
        public bool? IdFlag0 { get; init; }

        /// <summary>
        /// The primary key identifier of the Equipment.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The Opcenter QuantityFlag0 input field.
        /// </summary>
        public bool? QuantityFlag0 { get; init; }

        /// <summary>
        /// The quantity that is stored in the equipment.
        /// </summary>
        public decimal Quantity { get; }
    }
}
