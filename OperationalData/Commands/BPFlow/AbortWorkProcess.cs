namespace Opcenter.Sdk.OperationalData.Commands.BPFlow;

/// <summary>
/// Terminates a Work Process. Termination is a general verb causing either the cancelation or abort of the
/// Work Process, depending on its current status.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class AbortWorkProcess
    : AppCommandBase<AbortWorkProcess, AbortWorkProcess.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AbortWorkProcess(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AbortWorkProcess.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Work Process to be terminated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Work Process to be terminated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// A unified identifier for a chain of commands/events.
        /// </summary>
        public Guid? ChainId { get; init; }
    }
}
