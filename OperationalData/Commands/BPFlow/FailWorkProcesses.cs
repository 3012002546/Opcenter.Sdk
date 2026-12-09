namespace Opcenter.Sdk.OperationalData.Commands.BPFlow;

/// <summary>
/// Composite Command which fails the selected work processes.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class FailWorkProcesses
    : AppCommandBase<FailWorkProcesses, FailWorkProcesses.Request, FailWorkProcesses.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public FailWorkProcesses(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for FailWorkProcesses.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// The Opcenter Ids input field.
        /// </summary>
        public List<Guid>? Ids { get; init; }
    }

    /// <summary>
    /// The result returned by FailWorkProcesses.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The Opcenter FailedWorkProcessIds output field.
        /// </summary>
        public List<Guid>? FailedWorkProcessIds { get; init; }

        /// <summary>
        /// The Opcenter NotFailedWorkProcessIds output field.
        /// </summary>
        public List<Guid>? NotFailedWorkProcessIds { get; init; }
    }
}
