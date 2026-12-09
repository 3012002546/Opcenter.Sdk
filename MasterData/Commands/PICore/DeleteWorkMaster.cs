namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Logically deletes a Work Master.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class DeleteWorkMaster
    : AppCommandBase<DeleteWorkMaster, DeleteWorkMaster.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteWorkMaster(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteWorkMaster.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The identifier of the Work Master to be deleted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The identifier of the Work Master to be deleted.
        /// </summary>
        public Guid Id { get; }
    }
}
