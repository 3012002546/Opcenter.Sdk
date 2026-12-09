namespace Opcenter.Sdk.OperationalData.Commands.BPFlow;

/// <summary>
/// Composite Command which pauses the selected work processes
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class PauseWorkProcesses
    : AppCommandBase<PauseWorkProcesses, PauseWorkProcesses.Request, PauseWorkProcesses.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public PauseWorkProcesses(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for PauseWorkProcesses.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// The Opcenter Ids input field.
        /// </summary>
        public List<Guid>? Ids { get; init; }
    }

    /// <summary>
    /// The result returned by PauseWorkProcesses.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The Opcenter PausedWorkProcessIds output field.
        /// </summary>
        public List<Guid>? PausedWorkProcessIds { get; init; }

        /// <summary>
        /// The Opcenter NotPausedWorkProcessIds output field.
        /// </summary>
        public List<Guid>? NotPausedWorkProcessIds { get; init; }
    }
}
