namespace Opcenter.Sdk.OperationalData.Commands.UDM;

/// <summary>
/// Associates an existing Task to the specified Work Order and Work Order Operation by creating a
/// WorkOrderContext Entity.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public sealed class CreateWorkOrderContext
    : AppCommandBase<CreateWorkOrderContext, CreateWorkOrderContext.Request, CreateWorkOrderContext.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateWorkOrderContext(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateWorkOrderContext.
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
        /// The natural key identifier of the Work Order related to the Task. Maximum length: 255
        /// </summary>
        public string? WorkOrderNId { get; init; }

        /// <summary>
        /// The natural key identifier of the Work Order Operation related to the Task. Maximum length: 255
        /// </summary>
        public string? WorkOrderOperationNId { get; init; }

        /// <summary>
        /// The primary key identifier of the Task.
        /// </summary>
        public Guid TaskId { get; }
    }

    /// <summary>
    /// The result returned by CreateWorkOrderContext.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the Work Order Context.
        /// </summary>
        public Guid? WorkOrderContextId { get; init; }
    }
}
