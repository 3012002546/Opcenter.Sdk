namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Deletes a list of Work Master Operation.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class DeleteWorkMasterOperations
    : AppCommandBase<DeleteWorkMasterOperations, DeleteWorkMasterOperations.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteWorkMasterOperations(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteWorkMasterOperations.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="ids">
        /// List of Work Master Operation to be deleted.
        /// </param>
        public Request(List<Guid> ids)
        {
            ArgumentNullException.ThrowIfNull(ids);

            Ids = ids;
        }

        /// <summary>
        /// List of Work Master Operation to be deleted.
        /// </summary>
        public List<Guid> Ids { get; }
    }
}
