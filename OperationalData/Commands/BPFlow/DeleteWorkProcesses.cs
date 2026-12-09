namespace Opcenter.Sdk.OperationalData.Commands.BPFlow;

/// <summary>
/// It deletes all the selected work processes
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class DeleteWorkProcesses
    : AppCommandBase<DeleteWorkProcesses, DeleteWorkProcesses.Request, DeleteWorkProcesses.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteWorkProcesses(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteWorkProcesses.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// The Opcenter Ids input field.
        /// </summary>
        public List<Guid>? Ids { get; init; }
    }

    /// <summary>
    /// The result returned by DeleteWorkProcesses.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The Opcenter DeletedWorkProcessIds output field.
        /// </summary>
        public List<Guid>? DeletedWorkProcessIds { get; init; }

        /// <summary>
        /// The Opcenter NotDeletedWorkProcessIds output field.
        /// </summary>
        public List<Guid>? NotDeletedWorkProcessIds { get; init; }
    }
}
