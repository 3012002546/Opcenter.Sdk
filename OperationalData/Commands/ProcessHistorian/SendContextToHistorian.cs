namespace Opcenter.Sdk.OperationalData.Commands.ProcessHistorian;

/// <summary>
/// Send a context to Historian server. For future use.
/// </summary>
[OpcenterApp(OpcenterApps.ProcessHistorian)]
public sealed class SendContextToHistorian
    : AppCommandBase<SendContextToHistorian, SendContextToHistorian.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SendContextToHistorian(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SendContextToHistorian.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="workOrderNId">
        /// The natural identifier of the Work Order. Maximum length: 255
        /// </param>
        /// <param name="workOrderOperationNId">
        /// The natural identifier of the Work Order Operation. Maximum length: 255
        /// </param>
        /// <param name="equipmentNId">
        /// The natural identifier of the Equipment. Maximum length: 255
        /// </param>
        /// <param name="timestamp">
        /// The system time at which the equipment is allocated or released by the work order operation of
        /// work order.
        /// </param>
        /// <param name="sendingType">
        /// The type of sending.
        /// </param>
        public Request(
            string workOrderNId,
            string workOrderOperationNId,
            string equipmentNId,
            DateTimeOffset timestamp,
            Opcenter.Sdk.OperationalData.Entitys.Types.ProcessHistorian_OP.Contracts.SendingTypeEnum sendingType)
        {
            ArgumentNullException.ThrowIfNull(workOrderNId);
            ArgumentNullException.ThrowIfNull(workOrderOperationNId);
            ArgumentNullException.ThrowIfNull(equipmentNId);

            WorkOrderNId = workOrderNId;
            WorkOrderOperationNId = workOrderOperationNId;
            EquipmentNId = equipmentNId;
            Timestamp = timestamp;
            SendingType = sendingType;
        }

        /// <summary>
        /// The natural identifier of the Work Order. Maximum length: 255
        /// </summary>
        public string WorkOrderNId { get; }

        /// <summary>
        /// The natural identifier of the Work Order Operation. Maximum length: 255
        /// </summary>
        public string WorkOrderOperationNId { get; }

        /// <summary>
        /// The natural identifier of the Equipment. Maximum length: 255
        /// </summary>
        public string EquipmentNId { get; }

        /// <summary>
        /// The system time at which the equipment is allocated or released by the work order operation of
        /// work order.
        /// </summary>
        public DateTimeOffset Timestamp { get; }

        /// <summary>
        /// The type of sending.
        /// </summary>
        public global::Opcenter.Sdk.OperationalData.Entitys.Types.ProcessHistorian_OP.Contracts.SendingTypeEnum SendingType { get; }
    }
}
