namespace Opcenter.Sdk.OperationalData.Commands.BPFlow;

/// <summary>
/// Composite Command which aborts the selected work processes.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class AbortWorkProcesses
    : AppCommandBase<AbortWorkProcesses, AbortWorkProcesses.Request, AbortWorkProcesses.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AbortWorkProcesses(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AbortWorkProcesses.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// The Opcenter Ids input field.
        /// </summary>
        public List<Guid>? Ids { get; init; }
    }

    /// <summary>
    /// The result returned by AbortWorkProcesses.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The Opcenter AbortedWorkProcessIds output field.
        /// </summary>
        public List<Guid>? AbortedWorkProcessIds { get; init; }

        /// <summary>
        /// The Opcenter NotAbortedWorkProcessIds output field.
        /// </summary>
        public List<Guid>? NotAbortedWorkProcessIds { get; init; }
    }
}
