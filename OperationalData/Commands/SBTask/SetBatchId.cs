namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// Assigns the identifier of the batch created in control system to the SBTask.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class SetBatchId
    : AppCommandBase<SetBatchId, SetBatchId.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetBatchId(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetBatchId.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="taskId">
        /// The identifier of the SBTask.
        /// </param>
        /// <param name="batchId">
        /// The identifier of the batch created in control system. Maximum length: 255
        /// </param>
        public Request(Guid taskId, string batchId)
        {
            ArgumentNullException.ThrowIfNull(batchId);

            TaskId = taskId;
            BatchId = batchId;
        }

        /// <summary>
        /// The identifier of the SBTask.
        /// </summary>
        public Guid TaskId { get; }

        /// <summary>
        /// The identifier of the batch created in control system. Maximum length: 255
        /// </summary>
        public string BatchId { get; }
    }
}
