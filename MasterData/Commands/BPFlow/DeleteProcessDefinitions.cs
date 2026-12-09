namespace Opcenter.Sdk.MasterData.Commands.BPFlow;

/// <summary>
/// It deletes the selected process definitions
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class DeleteProcessDefinitions
    : AppCommandBase<DeleteProcessDefinitions, DeleteProcessDefinitions.Request, DeleteProcessDefinitions.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteProcessDefinitions(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteProcessDefinitions.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// The Opcenter Ids input field.
        /// </summary>
        public List<Guid>? Ids { get; init; }
    }

    /// <summary>
    /// The result returned by DeleteProcessDefinitions.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The Opcenter DeletedWorkProcessDefinitionIds output field.
        /// </summary>
        public List<Guid>? DeletedWorkProcessDefinitionIds { get; init; }

        /// <summary>
        /// The Opcenter NotDeletedWorkProcessDefinitionIds output field.
        /// </summary>
        public List<Guid>? NotDeletedWorkProcessDefinitionIds { get; init; }
    }
}
