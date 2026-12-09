namespace Opcenter.Sdk.OperationalData.Commands.BPFlow;

/// <summary>
/// It cancels the multiple work Processes together.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class CancelWorkProcesses
    : AppCommandBase<CancelWorkProcesses, CancelWorkProcesses.Request, CancelWorkProcesses.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CancelWorkProcesses(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CancelWorkProcesses.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// The Opcenter Ids input field.
        /// </summary>
        public List<Guid>? Ids { get; init; }
    }

    /// <summary>
    /// The result returned by CancelWorkProcesses.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The Opcenter CancelledWorkProcessIds output field.
        /// </summary>
        public List<Guid>? CancelledWorkProcessIds { get; init; }

        /// <summary>
        /// The Opcenter NotCancelledWorkProcessIds output field.
        /// </summary>
        public List<Guid>? NotCancelledWorkProcessIds { get; init; }
    }
}
