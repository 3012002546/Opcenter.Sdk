namespace Opcenter.Sdk.MasterData.Commands.BPFlow;

/// <summary>
/// Deletes an existing Process Context Defintion User Field.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class DeleteProcessContextDefinitionUserField
    : AppCommandBase<DeleteProcessContextDefinitionUserField, DeleteProcessContextDefinitionUserField.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteProcessContextDefinitionUserField(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteProcessContextDefinitionUserField.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Process Context Defintion User Field to be deleted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Process Context Defintion User Field to be deleted.
        /// </summary>
        public Guid Id { get; }
    }
}
