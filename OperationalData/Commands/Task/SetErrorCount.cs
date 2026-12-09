namespace Opcenter.Sdk.OperationalData.Commands.Task;

/// <summary>
/// Sets the value of the Error Count and fires the event ErrorCountChanged.
/// </summary>
[OpcenterApp(OpcenterApps.Task)]
public sealed class SetErrorCount
    : AppCommandBase<SetErrorCount, SetErrorCount.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetErrorCount(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetErrorCount.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Task.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Task.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The value of the Error Count to be set.
        /// </summary>
        public int? ErrorCount { get; init; }
    }
}
