namespace Opcenter.Sdk.OperationalData.Commands.BPFlow;

/// <summary>
/// Composite command which resumes the selected work processes
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class ResumeWorkProcesses
    : AppCommandBase<ResumeWorkProcesses, ResumeWorkProcesses.Request, ResumeWorkProcesses.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ResumeWorkProcesses(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ResumeWorkProcesses.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// The Opcenter Ids input field.
        /// </summary>
        public List<Guid>? Ids { get; init; }
    }

    /// <summary>
    /// The result returned by ResumeWorkProcesses.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The Opcenter ResumedWorkProcessIds output field.
        /// </summary>
        public List<Guid>? ResumedWorkProcessIds { get; init; }

        /// <summary>
        /// The Opcenter NotResumedWorkProcessIds output field.
        /// </summary>
        public List<Guid>? NotResumedWorkProcessIds { get; init; }
    }
}
