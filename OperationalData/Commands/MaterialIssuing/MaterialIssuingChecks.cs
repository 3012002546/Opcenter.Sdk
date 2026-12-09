namespace Opcenter.Sdk.OperationalData.Commands.MaterialIssuing;

/// <summary>
/// Performs the necessary checks for Material Issuing activities.
/// </summary>
[OpcenterApp(OpcenterApps.MaterialIssuing)]
public sealed class MaterialIssuingChecks
    : AppCommandBase<MaterialIssuingChecks, MaterialIssuingChecks.Request, MaterialIssuingChecks.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public MaterialIssuingChecks(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for MaterialIssuingChecks.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="mTUNId">
        /// The natural identifier of the MTU. Maximum length: 255
        /// </param>
        /// <param name="taskId">
        /// The primary key identifier of the Task.
        /// </param>
        public Request(string mTUNId, Guid taskId)
        {
            ArgumentNullException.ThrowIfNull(mTUNId);

            MTUNId = mTUNId;
            TaskId = taskId;
        }

        /// <summary>
        /// The natural identifier of the MTU. Maximum length: 255
        /// </summary>
        public string MTUNId { get; }

        /// <summary>
        /// The primary key identifier of the Task.
        /// </summary>
        public Guid TaskId { get; }

        /// <summary>
        /// (Optional) Natural identifier of the Work Order Operatrion Maximum length: 255
        /// </summary>
        public string? WoOpNId { get; init; }

        /// <summary>
        /// Natulal Identifier of the Work Order Maximum length: 255
        /// </summary>
        public string? WorkOrderNId { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? TaskTypeNId { get; init; }
    }

    /// <summary>
    /// The result returned by MaterialIssuingChecks.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of results of each performed checks.
        /// </summary>
        public List<global::Opcenter.Sdk.OperationalData.Entitys.Types.PICore_OP.Contracts.ApplicationLog>? CheckResults { get; init; }
    }
}
