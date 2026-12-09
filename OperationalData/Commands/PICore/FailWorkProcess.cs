namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Aborts and Sets the failed status of a WorkProcess.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class FailWorkProcess
    : AppCommandBase<FailWorkProcess, FailWorkProcess.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public FailWorkProcess(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for FailWorkProcess.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Work Process.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Work Process.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// A unified identifier for a chain of commands/events.
        /// </summary>
        public Guid? ChainId { get; init; }
    }
}
