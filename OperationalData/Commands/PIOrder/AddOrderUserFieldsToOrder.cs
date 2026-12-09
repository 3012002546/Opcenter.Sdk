namespace Opcenter.Sdk.OperationalData.Commands.PIOrder;

/// <summary>
/// Adds one or more User Fields to an Order. Verifies that the Order is not frozen. If frozen, it raizes the
/// error 11202.
/// </summary>
[OpcenterApp(OpcenterApps.PIOrder)]
public sealed class AddOrderUserFieldsToOrder
    : AppCommandBase<AddOrderUserFieldsToOrder, AddOrderUserFieldsToOrder.Request, AddOrderUserFieldsToOrder.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AddOrderUserFieldsToOrder(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AddOrderUserFieldsToOrder.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The key identifier of the Order.
        /// </param>
        /// <param name="orderUserFields">
        /// The list of User Fields to be added to the Order.
        /// </param>
        public Request(
            Guid id,
            List<Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.UserFieldParameterType> orderUserFields)
        {
            ArgumentNullException.ThrowIfNull(orderUserFields);

            Id = id;
            OrderUserFields = orderUserFields;
        }

        /// <summary>
        /// The key identifier of the Order.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The list of User Fields to be added to the Order.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.UserFieldParameterType> OrderUserFields { get; }
    }

    /// <summary>
    /// The result returned by AddOrderUserFieldsToOrder.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of identifiers of the Order User Fields that have been added.
        /// </summary>
        public List<Guid>? OrderUserFieldIds { get; init; }
    }
}
