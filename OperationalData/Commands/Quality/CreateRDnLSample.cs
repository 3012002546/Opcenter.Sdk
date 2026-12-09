namespace Opcenter.Sdk.OperationalData.Commands.Quality;

/// <summary>
/// Creates a Sample in Opcenter Laboratory based on the Sample Type and adds EXFNTaskId attribute to the
/// Sample. The attribute contains the identifier of the concerned Quality Task.
/// </summary>
[OpcenterApp(OpcenterApps.Quality)]
public sealed class CreateRDnLSample
    : AppCommandBase<CreateRDnLSample, CreateRDnLSample.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateRDnLSample(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateRDnLSample.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="taskId">
        /// The natural identifier of the Quality Task associated to creation of Sample.
        /// </param>
        public Request(Guid taskId)
        {
            TaskId = taskId;
        }

        /// <summary>
        /// The natural identifier of the Quality Task associated to creation of Sample.
        /// </summary>
        public Guid TaskId { get; }
    }
}
