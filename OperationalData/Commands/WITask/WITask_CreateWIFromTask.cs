namespace Opcenter.Sdk.OperationalData.Commands.WITask;

/// <summary>
/// Creates a Work Instruction from Task.
/// </summary>
[OpcenterApp(OpcenterApps.WITask)]
public sealed class WITask_CreateWIFromTask
    : AppCommandBase<WITask_CreateWIFromTask, WITask_CreateWIFromTask.Request, WITask_CreateWIFromTask.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public WITask_CreateWIFromTask(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for WITask_CreateWIFromTask.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="taskId">
        /// The primary key identifier of the Task through which the Work Instruction needs to be created.
        /// </param>
        public Request(Guid taskId)
        {
            TaskId = taskId;
        }

        /// <summary>
        /// The Opcenter TaskIdFlag0 input field.
        /// </summary>
        public bool? TaskIdFlag0 { get; init; }

        /// <summary>
        /// The primary key identifier of the Task through which the Work Instruction needs to be created.
        /// </summary>
        public Guid TaskId { get; }
    }

    /// <summary>
    /// The result returned by WITask_CreateWIFromTask.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the newly created Work Instruction.
        /// </summary>
        public Guid? WorkInstructionId { get; init; }
    }
}
