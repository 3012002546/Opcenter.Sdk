namespace Opcenter.Sdk.OperationalData.Commands.MaterialIssuing;

/// <summary>
/// Takes part of the source Material Tracking Unit (MTU) quantity (source quantity) to create a new MTU. The
/// new MTU inherits Material, Material Lot, Properties and Location (Equipment or MTU Aggregate) from the
/// source MTU and becomes a Material Requirement of the Work Order Operation with the sequence given as
/// input. If an MTU Template is specified as input, the new MTU inherits its state machine and properties. If
/// no input quantity is specified (Quantity.QuantityValue =0 or Quantity.QuantityValue = NULL), the entire
/// source MTU quantity is taken, setting the source MTU quantity to zero. The taken quantity must be
/// expressed with the same Unit of Measure as the source quantity. You can use a different Unit of Measure
/// only if it belongs to the same dimension. The command:
/// </summary>
[OpcenterApp(OpcenterApps.MaterialIssuing)]
public sealed class PrepareMaterial
    : AppCommandBase<PrepareMaterial, PrepareMaterial.Request, PrepareMaterial.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public PrepareMaterial(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for PrepareMaterial.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="mTUNId">
        /// The natural identifier of the source MTU. Maximum length: 255
        /// </param>
        /// <param name="quantity">
        /// The quantity that must be taken from the source MTU.
        /// </param>
        /// <param name="workOrderNId">
        /// The natural identifier of the Work Order. Maximum length: 255
        /// </param>
        /// <param name="workOrderOperationNId">
        /// The natural identifier of the Work Order Operation. Maximum length: 255
        /// </param>
        /// <param name="sequence">
        /// The position of the Material Requirement under the specified Work Order Operation.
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
        /// The natural identifier of the source MTU. Maximum length: 255
        /// </summary>
        public string MTUNId { get; }

        /// <summary>
        /// The quantity that must be taken from the source MTU.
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
        /// The position of the Material Requirement under the specified Work Order Operation.
        /// </summary>
        public int Sequence { get; }

        /// <summary>
        /// The natural key identifier of a Template that will be used for the creation of the new MTU.
        /// Maximum length: 255
        /// </summary>
        public string? MTUTemplateNId { get; init; }

        /// <summary>
        /// A set of optional properties used to define the operation context. You can customize the command
        /// behavior by setting the following property Force_MTU_status_propagation: set to TRUE, if you want
        /// to create the new MTU with the same State Machine and Status of the Source MTU
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeCreate>? CustomFields { get; init; }
    }

    /// <summary>
    /// The result returned by PrepareMaterial.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The natural identifier of the MTU created during the preparation Maximum length: 255
        /// </summary>
        public string? CreatedMTUNId { get; init; }
    }
}
