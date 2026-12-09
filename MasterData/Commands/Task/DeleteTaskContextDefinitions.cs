namespace Opcenter.Sdk.MasterData.Commands.Task;

/// <summary>
/// Deletes the selected Task Context Definitions.
/// </summary>
[OpcenterApp(OpcenterApps.Task)]
public sealed class DeleteTaskContextDefinitions
    : AppCommandBase<DeleteTaskContextDefinitions, DeleteTaskContextDefinitions.Request, DeleteTaskContextDefinitions.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteTaskContextDefinitions(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteTaskContextDefinitions.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="ids">
        /// The Opcenter Ids input field.
        /// </param>
        public Request(List<Guid> ids)
        {
            ArgumentNullException.ThrowIfNull(ids);

            Ids = ids;
        }

        /// <summary>
        /// The Opcenter Ids input field.
        /// </summary>
        public List<Guid> Ids { get; }
    }

    /// <summary>
    /// The result returned by DeleteTaskContextDefinitions.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The Opcenter DeletedTaskContextDefinitionIds output field.
        /// </summary>
        public List<Guid>? DeletedTaskContextDefinitionIds { get; init; }

        /// <summary>
        /// The Opcenter NotDeletedTaskContextDefinitionIds output field.
        /// </summary>
        public List<Guid>? NotDeletedTaskContextDefinitionIds { get; init; }
    }
}
