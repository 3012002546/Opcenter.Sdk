namespace Opcenter.Sdk.MasterData.Commands.Task;

/// <summary>
/// Deletes the selected Task Definitions.
/// </summary>
[OpcenterApp(OpcenterApps.Task)]
public sealed class DeleteTaskDefinitions
    : AppCommandBase<DeleteTaskDefinitions, DeleteTaskDefinitions.Request, DeleteTaskDefinitions.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteTaskDefinitions(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteTaskDefinitions.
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
    /// The result returned by DeleteTaskDefinitions.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The Opcenter DeletedTaskDefinitionIds output field.
        /// </summary>
        public List<Guid>? DeletedTaskDefinitionIds { get; init; }

        /// <summary>
        /// The Opcenter NotDeletedTaskDefinitionIds output field.
        /// </summary>
        public List<Guid>? NotDeletedTaskDefinitionIds { get; init; }
    }
}
