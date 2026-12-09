using Opcenter.Sdk.OperationalData.Entitys.Types.PIOrder_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.PIOrder;

/// <summary>
/// Adds one or more Operations to an Order. Verifies that the submitted Order exists in the database
/// (according to the ID given as input) and that it is not frozen. If frozen, it raises the error 11202. If
/// the execution of the command AddOrderOperationsToOrder is successful, it raises an event
/// OrderOperationsAddedToOrder when the new operation data is saved in the database.
/// </summary>
[OpcenterApp(OpcenterApps.PIOrder)]
public sealed class AddOrderOperationsToOrder
    : AppCommandBase<AddOrderOperationsToOrder, AddOrderOperationsToOrder.Request, AddOrderOperationsToOrder.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AddOrderOperationsToOrder(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AddOrderOperationsToOrder.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="orderOperations">
        /// The list of Operations to be added to the Order.
        /// </param>
        /// <param name="orderId">
        /// The key identifier of the Order.
        /// </param>
        public Request(
            List<Opcenter.Sdk.OperationalData.Entitys.Types.PIOrder_OP.Contracts.ReferenceOrderOperationParameterType> orderOperations,
            Guid orderId)
        {
            ArgumentNullException.ThrowIfNull(orderOperations);

            OrderOperations = orderOperations;
            OrderId = orderId;
        }

        /// <summary>
        /// The list of Operations to be added to the Order.
        /// </summary>
        public List<ReferenceOrderOperationParameterType> OrderOperations { get; }

        /// <summary>
        /// The key identifier of the Order.
        /// </summary>
        public Guid OrderId { get; }
    }

    /// <summary>
    /// The result returned by AddOrderOperationsToOrder.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of identifiers of the Order Operations that have been added.
        /// </summary>
        public List<Guid>? OrderOperationIds { get; init; }
    }
}
