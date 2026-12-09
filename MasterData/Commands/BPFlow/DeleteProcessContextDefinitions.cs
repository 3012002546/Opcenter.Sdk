namespace Opcenter.Sdk.MasterData.Commands.BPFlow;

/// <summary>
/// It deletes all the selected process context definitions
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class DeleteProcessContextDefinitions
    : AppCommandBase<DeleteProcessContextDefinitions, DeleteProcessContextDefinitions.Request, DeleteProcessContextDefinitions.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteProcessContextDefinitions(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteProcessContextDefinitions.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// The Opcenter Ids input field.
        /// </summary>
        public List<Guid>? Ids { get; init; }
    }

    /// <summary>
    /// The result returned by DeleteProcessContextDefinitions.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The Opcenter DeletedWorkProcessContextDefinitionIds output field.
        /// </summary>
        public List<Guid>? DeletedWorkProcessContextDefinitionIds { get; init; }

        /// <summary>
        /// The Opcenter NotDeletedWorkProcessContextDefinitionIds output field.
        /// </summary>
        public List<Guid>? NotDeletedWorkProcessContextDefinitionIds { get; init; }
    }
}
