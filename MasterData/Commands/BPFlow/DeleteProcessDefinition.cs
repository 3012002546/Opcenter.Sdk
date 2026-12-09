namespace Opcenter.Sdk.MasterData.Commands.BPFlow;

/// <summary>
/// Deletes an existing Process Definition.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class DeleteProcessDefinition
    : AppCommandBase<DeleteProcessDefinition, DeleteProcessDefinition.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteProcessDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteProcessDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Process Definition to be deleted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Process Definition to be deleted.
        /// </summary>
        public Guid Id { get; }
    }
}
