using Opcenter.Sdk.OperationalData.Entitys.Types.PIOrder_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.PIOrder;

/// <summary>
/// Associates Equipment Requirements to Order Operation. Verifies that:
/// </summary>
[OpcenterApp(OpcenterApps.PIOrder)]
public sealed class AddOrderOperationEquipmentRequirementsToOrderOperation
    : AppCommandBase<AddOrderOperationEquipmentRequirementsToOrderOperation, AddOrderOperationEquipmentRequirementsToOrderOperation.Request, AddOrderOperationEquipmentRequirementsToOrderOperation.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AddOrderOperationEquipmentRequirementsToOrderOperation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AddOrderOperationEquipmentRequirementsToOrderOperation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="orderOperationId">
        /// The primary key identifier of the Order Operation to be updated.
        /// </param>
        /// <param name="orderOperationEquipmentRequirements">
        /// The list of Order Operation Equipment Requirements to be added.
        /// </param>
        public Request(
            Guid orderOperationId,
            List<Opcenter.Sdk.OperationalData.Entitys.Types.PIOrder_OP.Contracts.ReferenceOrderOperationEquipmentRequirementParameterType> orderOperationEquipmentRequirements)
        {
            ArgumentNullException.ThrowIfNull(orderOperationEquipmentRequirements);

            OrderOperationId = orderOperationId;
            OrderOperationEquipmentRequirements = orderOperationEquipmentRequirements;
        }

        /// <summary>
        /// The primary key identifier of the Order Operation to be updated.
        /// </summary>
        public Guid OrderOperationId { get; }

        /// <summary>
        /// The list of Order Operation Equipment Requirements to be added.
        /// </summary>
        public List<ReferenceOrderOperationEquipmentRequirementParameterType> OrderOperationEquipmentRequirements { get; }
    }

    /// <summary>
    /// The result returned by AddOrderOperationEquipmentRequirementsToOrderOperation.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of primary key identifier of the Equipment Requirements that have been associated to the
        /// Order Operation.
        /// </summary>
        public List<Guid>? OrderOperationEquipmentRequirementIds { get; init; }
    }
}
