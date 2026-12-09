namespace Opcenter.Sdk.OperationalData.Commands.MaterialIssuing;

/// <summary>
/// Checks the Material Tracking Unit against the Work Order Operation Material Requirement. The Command may
/// return the following error and warning codes:
/// </summary>
[OpcenterApp(OpcenterApps.MaterialIssuing)]
public sealed class CheckConsistencyWithMaterialRequirement
    : AppCommandBase<CheckConsistencyWithMaterialRequirement, CheckConsistencyWithMaterialRequirement.Request, CheckConsistencyWithMaterialRequirement.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CheckConsistencyWithMaterialRequirement(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CheckConsistencyWithMaterialRequirement.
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
    }

    /// <summary>
    /// The result returned by CheckConsistencyWithMaterialRequirement.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The result of the check performed on the Material Requirement.
        /// </summary>
        public List<global::Opcenter.Sdk.OperationalData.Entitys.Types.PICore_OP.Contracts.ApplicationLog>? CheckResult { get; init; }
    }
}
