namespace Opcenter.Sdk.MasterData.Commands.Task;

/// <summary>
/// Deletes an existing Task Definition.
/// </summary>
[OpcenterApp(OpcenterApps.Task)]
public sealed class DeleteTaskDefinition
    : AppCommandBase<DeleteTaskDefinition, DeleteTaskDefinition.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteTaskDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteTaskDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Task Definition to be deleted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Task Definition to be deleted.
        /// </summary>
        public Guid Id { get; }
    }
}
