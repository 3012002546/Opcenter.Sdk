namespace Opcenter.Sdk.OperationalData.Commands.PIOrder;

/// <summary>
/// Updates an Order. When the Order is updated, the command raises the OrderUpdated event. The command checks
/// the Order:
/// </summary>
[OpcenterApp(OpcenterApps.PIOrder)]
public sealed class UpdateOrder
    : AppCommandBase<UpdateOrder, UpdateOrder.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateOrder(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateOrder.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Order to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Order to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The name assigned to the Order. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Order. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The date and time at which the Order is started.
        /// </summary>
        public DateTimeOffset? ActualStartTime { get; init; }

        /// <summary>
        /// The date and time at which the Order is completed.
        /// </summary>
        public DateTimeOffset? ActualEndTime { get; init; }

        /// <summary>
        /// The natural key identifier of the Equipment. Maximum length: 255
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
        /// The date and time at which the Order is supposed to be started.
        /// </summary>
        public DateTimeOffset? PlannedStartTime { get; init; }

        /// <summary>
        /// The date and time at which the Order is supposed to be completed.
        /// </summary>
        public DateTimeOffset? PlannedEndTime { get; init; }

        /// <summary>
        /// The natural identifier of the Order State Machine. Maximum length: 255
        /// </summary>
        public string? StateMachineNId { get; init; }

        /// <summary>
        /// The quantity of Material.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.QuantityParameterType? Quantity { get; init; }

        /// <summary>
        /// Type of activity. Maximum length: 255
        /// </summary>
        public string? Type { get; init; }
    }
}
