namespace Opcenter.Sdk.MasterData.Commands.Task;

/// <summary>
/// Deletes an existing Task Context Defintion.
/// </summary>
[OpcenterApp(OpcenterApps.Task)]
public sealed class DeleteTaskContextDefinition
    : AppCommandBase<DeleteTaskContextDefinition, DeleteTaskContextDefinition.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteTaskContextDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteTaskContextDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Task Context Definition.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Task Context Definition.
        /// </summary>
        public Guid Id { get; }
    }
}
