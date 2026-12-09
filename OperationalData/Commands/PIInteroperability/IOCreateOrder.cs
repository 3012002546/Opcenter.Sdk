using Opcenter.Sdk.OperationalData.Entitys.Types.PIOrder_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.PIInteroperability;

/// <summary>
/// Creates an Order with all its associated Entities: User Fields, Operations, and Operation Requirements
/// (Materials, Parameters and Equipment). You can also specify the BoMNId and Revision of an existing Bill of
/// Materials, OR a list of Materials (Material Items) to add Material Requirements to the Operations. The BoM
/// Items or the Material Items can be already associated with a Catalog Operation. If the BoM Items or the
/// Material Items are associated with a Catalog Operation, linked to an Order Operation, they become the
/// Material Requirements of the Order Operation. If the BoM Items or the Material Items are associated with a
/// Catalog Operation, that is not linked to an Order Operation, they become the Material Requirements of a
/// newly created Order Operation. If the BoM Items or the Material Items are not associated with a Catalog
/// Operation, they become the Material Requirements of the Default Catalog Operation.
/// </summary>
[OpcenterApp(OpcenterApps.PIInteroperability)]
public sealed class IOCreateOrder
    : AppCommandBase<IOCreateOrder, IOCreateOrder.Request, IOCreateOrder.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public IOCreateOrder(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for IOCreateOrder.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="order">
        /// Order data including User Fields, Operations, Operation Requirements, BoM or Materials.
        /// </param>
        public Request(OrderParameterType order)
        {
            ArgumentNullException.ThrowIfNull(order);

            Order = order;
        }

        /// <summary>
        /// Order data including User Fields, Operations, Operation Requirements, BoM or Materials.
        /// </summary>
        public OrderParameterType Order { get; }

        /// <summary>
        /// List of Data Segregation Tags to be added to the Order.
        /// </summary>
        public List<string>? DataSegregationTags { get; init; }

        /// <summary>
        /// Order structure in B2MML format. Maximum length: Max
        /// </summary>
        public string? Bag { get; init; }
    }

    /// <summary>
    /// The result returned by IOCreateOrder.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// Logical identifier of the created Order.
        /// </summary>
        public Guid? OrderId { get; init; }
    }
}
