using Opcenter.Sdk.OperationalData.Entitys.Types.PIOrder_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.PIOrder;

/// <summary>
/// Associates to the specified Order Operation the list of Parameter Requirements. Verifies that: the Order
/// is not frozen, the Order Operation exists, there is not an existing parameter requirement with same
/// ParameterNId, that Parameter type matches the given value, that UoM is defined and exists for Quantity
/// type. Raised event: OrderOperationParameterRequirementsAddedToOrderOperation.
/// </summary>
[OpcenterApp(OpcenterApps.PIOrder)]
public sealed class AddOrderOperationParameterRequirementsToOrderOperation
    : AppCommandBase<AddOrderOperationParameterRequirementsToOrderOperation, AddOrderOperationParameterRequirementsToOrderOperation.Request, AddOrderOperationParameterRequirementsToOrderOperation.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AddOrderOperationParameterRequirementsToOrderOperation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AddOrderOperationParameterRequirementsToOrderOperation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="orderOperationId">
        /// The primary key identifier of the Order Operation to be updated.
        /// </param>
        /// <param name="orderOperationParameterRequirements">
        /// The list of Order Operation Parameter Requirements to be added.
        /// </param>
        public Request(
            Guid orderOperationId,
            List<Opcenter.Sdk.OperationalData.Entitys.Types.PIOrder_OP.Contracts.OrderOperationParameterRequirementParameterType> orderOperationParameterRequirements)
        {
            ArgumentNullException.ThrowIfNull(orderOperationParameterRequirements);

            OrderOperationId = orderOperationId;
            OrderOperationParameterRequirements = orderOperationParameterRequirements;
        }

        /// <summary>
        /// The primary key identifier of the Order Operation to be updated.
        /// </summary>
        public Guid OrderOperationId { get; }

        /// <summary>
        /// The list of Order Operation Parameter Requirements to be added.
        /// </summary>
        public List<OrderOperationParameterRequirementParameterType> OrderOperationParameterRequirements { get; }
    }

    /// <summary>
    /// The result returned by AddOrderOperationParameterRequirementsToOrderOperation.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of primary key identifier of the Parameter Requirements that have been associated to the
        /// Order Operation.
        /// </summary>
        public List<Guid>? OrderOperationParameterRequirementIds { get; init; }
    }
}
