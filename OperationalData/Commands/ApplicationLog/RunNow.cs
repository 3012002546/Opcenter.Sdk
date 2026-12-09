namespace Opcenter.Sdk.OperationalData.Commands.ApplicationLog;

/// <summary>
/// This Command will run a maintenance rule manually.
/// </summary>
[OpcenterApp(OpcenterApps.ApplicationLog)]
public sealed class RunNow
    : AppCommandBase<RunNow, RunNow.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public RunNow(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for RunNow.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Rule.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Rule.
        /// </summary>
        public Guid Id { get; }
    }
}
