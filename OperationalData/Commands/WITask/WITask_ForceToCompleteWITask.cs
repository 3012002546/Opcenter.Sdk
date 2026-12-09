namespace Opcenter.Sdk.OperationalData.Commands.WITask;

/// <summary>
/// This command will complete Work Instruction Task when the Work Instruction is completed.
/// </summary>
[OpcenterApp(OpcenterApps.WITask)]
public sealed class WITask_ForceToCompleteWITask
    : AppCommandBase<WITask_ForceToCompleteWITask, WITask_ForceToCompleteWITask.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public WITask_ForceToCompleteWITask(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for WITask_ForceToCompleteWITask.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="taskId">
        /// The primary key identifier of the Task.
        /// </param>
        public Request(Guid taskId)
        {
            TaskId = taskId;
        }

        /// <summary>
        /// The primary key identifier of the Task.
        /// </summary>
        public Guid TaskId { get; }
    }
}
