namespace Opcenter.Sdk.OperationalData.Commands.MaterialIssuing;

/// <summary>
/// Decreases the source Material Tracking Unit (MTU) quantity (source quantity). If no input quantity is
/// specified (Quantity.QuantityValue =0 or Quantity.QuantityValue = NULL), the entire source MTU quantity is
/// decreased, setting the source MTU quantity to zero. The quantity to decrease must be expressed with the
/// same Unit of Measure as the source quantity. You can use a different Unit of Measure only if it belongs to
/// the same dimension. The command:
/// </summary>
[OpcenterApp(OpcenterApps.MaterialIssuing)]
public sealed class ConsumeMaterial
    : AppCommandBase<ConsumeMaterial, ConsumeMaterial.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ConsumeMaterial(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ConsumeMaterial.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="mTUNId">
        /// The natural identifier of the MTU. Maximum length: 255
        /// </param>
        /// <param name="quantity">
        /// The quantity of Material that has to be taken from the MTU.
        /// </param>
        /// <param name="workOrderNId">
        /// The natural identifier of the Work Order. Maximum length: 255
        /// </param>
        /// <param name="workOrderOperationNId">
        /// The natural identifier of the Work Order Operation. Maximum length: 255
        /// </param>
        /// <param name="sequence">
        /// The number that specifies the order in which the Material Requirement will be used.
        /// </param>
        public Request(
            string mTUNId,
            Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.QuantityParameterType quantity,
            string workOrderNId,
            string workOrderOperationNId,
            int sequence)
        {
            ArgumentNullException.ThrowIfNull(mTUNId);
            ArgumentNullException.ThrowIfNull(quantity);
            ArgumentNullException.ThrowIfNull(workOrderNId);
            ArgumentNullException.ThrowIfNull(workOrderOperationNId);

            MTUNId = mTUNId;
            Quantity = quantity;
            WorkOrderNId = workOrderNId;
            WorkOrderOperationNId = workOrderOperationNId;
            Sequence = sequence;
        }

        /// <summary>
        /// The natural identifier of the MTU. Maximum length: 255
        /// </summary>
        public string MTUNId { get; }

        /// <summary>
        /// The quantity of Material that has to be taken from the MTU.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.QuantityParameterType Quantity { get; }

        /// <summary>
        /// The natural identifier of the Work Order. Maximum length: 255
        /// </summary>
        public string WorkOrderNId { get; }

        /// <summary>
        /// The natural identifier of the Work Order Operation. Maximum length: 255
        /// </summary>
        public string WorkOrderOperationNId { get; }

        /// <summary>
        /// The number that specifies the order in which the Material Requirement will be used.
        /// </summary>
        public int Sequence { get; }

        /// <summary>
        /// A set of optional properties used to define the operation context. You can customize the command
        /// behavior by setting the following property: ForceMTUstatus_propagation: set to TRUE, if you want
        /// to create the new MTU with the same State Machine and Status of the Source MTU
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeCreate>? CustomFields { get; init; }
    }
}
