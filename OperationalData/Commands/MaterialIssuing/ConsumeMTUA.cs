namespace Opcenter.Sdk.OperationalData.Commands.MaterialIssuing;

/// <summary>
/// Consumes each MTU from a Material Tracking Unit Aggregate by calling the ConsumeMaterial functional
/// transaction.
/// </summary>
[OpcenterApp(OpcenterApps.MaterialIssuing)]
public sealed class ConsumeMTUA
    : AppCommandBase<ConsumeMTUA, ConsumeMTUA.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ConsumeMTUA(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ConsumeMTUA.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="mTUANId">
        /// The Natural Identifier of the Material Tracking Unit Aggregate to be consumed. Maximum length: 255
        /// </param>
        /// <param name="workOrderNId">
        /// The Natural Identifier of the Work Order. Maximum length: 255
        /// </param>
        /// <param name="workOrderOperationNId">
        /// The Natural Identifier of the Work Order Operation. Maximum length: 255
        /// </param>
        public Request(string mTUANId, string workOrderNId, string workOrderOperationNId)
        {
            ArgumentNullException.ThrowIfNull(mTUANId);
            ArgumentNullException.ThrowIfNull(workOrderNId);
            ArgumentNullException.ThrowIfNull(workOrderOperationNId);

            MTUANId = mTUANId;
            WorkOrderNId = workOrderNId;
            WorkOrderOperationNId = workOrderOperationNId;
        }

        /// <summary>
        /// The Natural Identifier of the Material Tracking Unit Aggregate to be consumed. Maximum length: 255
        /// </summary>
        public string MTUANId { get; }

        /// <summary>
        /// The Natural Identifier of the Work Order. Maximum length: 255
        /// </summary>
        public string WorkOrderNId { get; }

        /// <summary>
        /// The Natural Identifier of the Work Order Operation. Maximum length: 255
        /// </summary>
        public string WorkOrderOperationNId { get; }

        /// <summary>
        /// The list of custom fields, that will be passed to the ConsumeMaterial functional transaction
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeCreate>? CustomFields { get; init; }
    }
}
