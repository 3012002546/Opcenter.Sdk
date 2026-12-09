namespace Opcenter.Sdk.OperationalData.Commands.PIOrder;

/// <summary>
/// Creates an Order. When the Order is created, the command raises the OrderCreated event. The command checks
/// the Order:
/// </summary>
[OpcenterApp(OpcenterApps.PIOrder)]
public sealed class CreateOrder
    : AppCommandBase<CreateOrder, CreateOrder.Request, CreateOrder.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateOrder(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateOrder.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the Order. Maximum length: 255
        /// </param>
        public Request(string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
        }

        /// <summary>
        /// The natural key identifier of the Order. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The date and time at which the Order is started.
        /// </summary>
        public DateTimeOffset? ActualStartTime { get; init; }

        /// <summary>
        /// The date and time at which the Order is completed.
        /// </summary>
        public DateTimeOffset? ActualEndTime { get; init; }

        /// <summary>
        /// Additional information on the Order. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The natural identifier of the Equipment. Maximum length: 255
        /// </summary>
        public string? EquipmentNId { get; init; }

        /// <summary>
        /// The natural identifier of the Material. Maximum length: 255
        /// </summary>
        public string? MaterialNId { get; init; }

        /// <summary>
        /// The revision of the Material. An empty field implies the usage of the current revision. Maximum
        /// length: 128.
        /// </summary>
        public string? MaterialRevision { get; init; }

        /// <summary>
        /// The name assigned to the Order. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The date and time at which the Order is supposed to be completed.
        /// </summary>
        public DateTimeOffset? PlannedEndTime { get; init; }

        /// <summary>
        /// The date and time at which the Order is supposed to be started.
        /// </summary>
        public DateTimeOffset? PlannedStartTime { get; init; }

        /// <summary>
        /// The quantity of Material.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.QuantityParameterType? Quantity { get; init; }

        /// <summary>
        /// The natural identifier of the Order State Machine. Maximum length: 255
        /// </summary>
        public string? StateMachineNId { get; init; }

        /// <summary>
        /// Type of activity. Maximum length: 255
        /// </summary>
        public string? Type { get; init; }
    }

    /// <summary>
    /// The result returned by CreateOrder.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The natural key identifier of the Order that has been created.
        /// </summary>
        public Guid? OrderId { get; init; }
    }
}
