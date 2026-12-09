namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// Sets the value of one or more SIMATIC Batch Parameters, using the configuration associated with the
/// specified Task. The command:
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class SetBatchParametersByTask
    : AppCommandBase<SetBatchParametersByTask, SetBatchParametersByTask.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetBatchParametersByTask(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetBatchParametersByTask.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="taskId">
        /// The Task primary key identifier.
        /// </param>
        public Request(Guid taskId)
        {
            TaskId = taskId;
        }

        /// <summary>
        /// The Task primary key identifier.
        /// </summary>
        public Guid TaskId { get; }
    }
}
