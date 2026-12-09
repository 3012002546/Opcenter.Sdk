namespace Opcenter.Sdk.MasterData.Commands.Task;

/// <summary>
/// Deletes an existing Task Definition Parameter.
/// </summary>
[OpcenterApp(OpcenterApps.Task)]
public sealed class DeleteTaskDefinitionParameter
    : AppCommandBase<DeleteTaskDefinitionParameter, DeleteTaskDefinitionParameter.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteTaskDefinitionParameter(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteTaskDefinitionParameter.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Task Definition Parameter to be deleted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Task Definition Parameter to be deleted.
        /// </summary>
        public Guid Id { get; }
    }
}
