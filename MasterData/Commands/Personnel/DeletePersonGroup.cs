namespace Opcenter.Sdk.MasterData.Commands.Personnel;

/// <summary>
/// Deletes one or more Person Groups.
/// </summary>
[OpcenterApp(OpcenterApps.Personnel)]
public sealed class DeletePersonGroup
    : AppCommandBase<DeletePersonGroup, DeletePersonGroup.Request, DeletePersonGroup.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeletePersonGroup(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeletePersonGroup.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="ids">
        /// List of the primary key identifier of the Person Groups to be deleted.
        /// </param>
        public Request(List<Guid> ids)
        {
            ArgumentNullException.ThrowIfNull(ids);

            Ids = ids;
        }

        /// <summary>
        /// List of the primary key identifier of the Person Groups to be deleted.
        /// </summary>
        public List<Guid> Ids { get; }
    }

    /// <summary>
    /// The result returned by DeletePersonGroup.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of the primary key identifiers of Person Groups for which the delete command failed.
        /// </summary>
        public List<Guid>? NotDeletedIds { get; init; }
    }
}
