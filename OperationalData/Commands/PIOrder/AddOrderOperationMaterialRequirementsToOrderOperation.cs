using Opcenter.Sdk.OperationalData.Entitys.Types.PIOrder_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.PIOrder;

/// <summary>
/// Associates, to the specified Order Operation, the list of Material Requirements. Verifies that:
/// </summary>
[OpcenterApp(OpcenterApps.PIOrder)]
public sealed class AddOrderOperationMaterialRequirementsToOrderOperation
    : AppCommandBase<AddOrderOperationMaterialRequirementsToOrderOperation, AddOrderOperationMaterialRequirementsToOrderOperation.Request, AddOrderOperationMaterialRequirementsToOrderOperation.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AddOrderOperationMaterialRequirementsToOrderOperation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AddOrderOperationMaterialRequirementsToOrderOperation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="orderOperationId">
        /// The primary key identifier of the Order Operation to be updated.
        /// </param>
        /// <param name="orderOperationMaterialRequirements">
        /// The list of Order Operation Material Requirements to be added.
        /// </param>
        public Request(
            Guid orderOperationId,
            List<Opcenter.Sdk.OperationalData.Entitys.Types.PIOrder_OP.Contracts.ReferenceOrderOperationMaterialRequirementParameterType> orderOperationMaterialRequirements)
        {
            ArgumentNullException.ThrowIfNull(orderOperationMaterialRequirements);

            OrderOperationId = orderOperationId;
            OrderOperationMaterialRequirements = orderOperationMaterialRequirements;
        }

        /// <summary>
        /// The primary key identifier of the Order Operation to be updated.
        /// </summary>
        public Guid OrderOperationId { get; }

        /// <summary>
        /// The list of Order Operation Material Requirements to be added.
        /// </summary>
        public List<ReferenceOrderOperationMaterialRequirementParameterType> OrderOperationMaterialRequirements { get; }
    }

    /// <summary>
    /// The result returned by AddOrderOperationMaterialRequirementsToOrderOperation.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of primary key identifier of the Material Requirements that have been associated to the
        /// Order Operation.
        /// </summary>
        public List<Guid>? OrderOperationMaterialRequirementIds { get; init; }
    }
}
