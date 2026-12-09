namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Records the assignment of the Actual Material to a Work Order Operation.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class RecordWorkOrderOperationActualMaterial
    : AppCommandBase<RecordWorkOrderOperationActualMaterial, RecordWorkOrderOperationActualMaterial.Request, RecordWorkOrderOperationActualMaterial.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public RecordWorkOrderOperationActualMaterial(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for RecordWorkOrderOperationActualMaterial.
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
        /// <param name="mTUNId">
        /// The natural identifier of the MTU. Maximum length: 255
        /// </param>
        public Request(string workOrderNId, string workOrderOperationNId, string mTUNId)
        {
            ArgumentNullException.ThrowIfNull(workOrderNId);
            ArgumentNullException.ThrowIfNull(workOrderOperationNId);
            ArgumentNullException.ThrowIfNull(mTUNId);

            WorkOrderNId = workOrderNId;
            WorkOrderOperationNId = workOrderOperationNId;
            MTUNId = mTUNId;
        }

        /// <summary>
        /// The natural identifier of the Order. Maximum length: 255
        /// </summary>
        public string? OrderNId { get; init; }

        /// <summary>
        /// The natural identifier of the Work Order. Maximum length: 255
        /// </summary>
        public string WorkOrderNId { get; }

        /// <summary>
        /// The natural identifier of the Work Order Operation. Maximum length: 255
        /// </summary>
        public string WorkOrderOperationNId { get; }

        /// <summary>
        /// Specifies the sequence number corresponding to the actual material setting.
        /// </summary>
        public int? ActualMaterialSequence { get; init; }

        /// <summary>
        /// The natural identifier of the Material. Maximum length: 255
        /// </summary>
        public string? MaterialNId { get; init; }

        /// <summary>
        /// The revision of the Material. Maximum length: 128.
        /// </summary>
        public string? MaterialRevision { get; init; }

        /// <summary>
        /// The natural identifier of the MTU. Maximum length: 255
        /// </summary>
        public string MTUNId { get; }

        /// <summary>
        /// The natural identifier of the Lot. Maximum length: 255
        /// </summary>
        public string? LotNId { get; init; }

        /// <summary>
        /// The quantity of Actual Material.
        /// </summary>
        public decimal? Quantity { get; init; }

        /// <summary>
        /// The natural identifier of the Unit of Measure used to express the quantity of the Actual Material.
        /// Maximum length: 255
        /// </summary>
        public string? UoMNId { get; init; }

        /// <summary>
        /// The natural identifier of the Equipment. Maximum length: 255
        /// </summary>
        public string? Equipment { get; init; }

        /// <summary>
        /// Specifies how the material has been used during the execution of the Work Order Operation. For
        /// example, the material could represent either the contribution or the result of the Work Order
        /// Operation. The pre-defined values that can be assigned to this property are: INPUT and OUTPUT.
        /// Maximum length: 255
        /// </summary>
        public string? Direction { get; init; }
    }

    /// <summary>
    /// The result returned by RecordWorkOrderOperationActualMaterial.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the recorded operation.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
