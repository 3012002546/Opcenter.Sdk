namespace Opcenter.Sdk.MasterData.Commands.Task;

/// <summary>
/// Deletes an existing Task Context Defintion User Field
/// </summary>
[OpcenterApp(OpcenterApps.Task)]
public sealed class DeleteTaskContextDefinitionUserField
    : AppCommandBase<DeleteTaskContextDefinitionUserField, DeleteTaskContextDefinitionUserField.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteTaskContextDefinitionUserField(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteTaskContextDefinitionUserField.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Task Context Definition User Field.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Task Context Definition User Field.
        /// </summary>
        public Guid Id { get; }
    }
}
