namespace Opcenter.Sdk.OperationalData.Commands.BPFlow;

/// <summary>
/// Resumes a Work Process.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class ResumeWorkProcess
    : AppCommandBase<ResumeWorkProcess, ResumeWorkProcess.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ResumeWorkProcess(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ResumeWorkProcess.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Work Process to be resumed.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Work Process to be resumed.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// A unified identifier for a chain of commands/events.
        /// </summary>
        public Guid? ChainId { get; init; }
    }
}
