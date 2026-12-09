namespace Opcenter.Sdk.OperationalData.Commands.MaterialIssuing;

/// <summary>
/// Loads one or more prepared Materials into a material carrier (a Material Tracking Unit Aggregate). Calls
/// the MoveMTUsToMTUAggregate Command as the action of the functional transaction.
/// </summary>
[OpcenterApp(OpcenterApps.MaterialIssuing)]
public sealed class LoadPreparedMaterialIntoCarrier
    : AppCommandBase<LoadPreparedMaterialIntoCarrier, LoadPreparedMaterialIntoCarrier.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public LoadPreparedMaterialIntoCarrier(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for LoadPreparedMaterialIntoCarrier.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="preparedMTUNIds">
        /// List of MTU natural identifiers.
        /// </param>
        /// <param name="mTUAggregateNId">
        /// The natural identifier of the MTU Aggregate. Maximum length: 255
        /// </param>
        /// <param name="workOrderNId">
        /// The natural identifier of the Work Order. Maximum length: 255
        /// </param>
        /// <param name="workOrderOperationNId">
        /// The natural identifier of the Work Order Operation. Maximum length: 255
        /// </param>
        public Request(
            List<string> preparedMTUNIds,
            string mTUAggregateNId,
            string workOrderNId,
            string workOrderOperationNId)
        {
            ArgumentNullException.ThrowIfNull(preparedMTUNIds);
            ArgumentNullException.ThrowIfNull(mTUAggregateNId);
            ArgumentNullException.ThrowIfNull(workOrderNId);
            ArgumentNullException.ThrowIfNull(workOrderOperationNId);

            PreparedMTUNIds = preparedMTUNIds;
            MTUAggregateNId = mTUAggregateNId;
            WorkOrderNId = workOrderNId;
            WorkOrderOperationNId = workOrderOperationNId;
        }

        /// <summary>
        /// Optional fields used to enrich the provided information about the Functional Transaction when
        /// firing the MTUOperationCompleted event.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeCreate>? CustomFields { get; init; }

        /// <summary>
        /// List of MTU natural identifiers.
        /// </summary>
        public List<string> PreparedMTUNIds { get; }

        /// <summary>
        /// The natural identifier of the MTU Aggregate. Maximum length: 255
        /// </summary>
        public string MTUAggregateNId { get; }

        /// <summary>
        /// The natural identifier of the Work Order. Maximum length: 255
        /// </summary>
        public string WorkOrderNId { get; }

        /// <summary>
        /// The natural identifier of the Work Order Operation. Maximum length: 255
        /// </summary>
        public string WorkOrderOperationNId { get; }
    }
}
