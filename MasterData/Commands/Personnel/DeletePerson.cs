namespace Opcenter.Sdk.MasterData.Commands.Personnel;

/// <summary>
/// Deletes one or more Persons
/// </summary>
[OpcenterApp(OpcenterApps.Personnel)]
public sealed class DeletePerson
    : AppCommandBase<DeletePerson, DeletePerson.Request, DeletePerson.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeletePerson(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeletePerson.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="ids">
        /// List of the primary key identifier of the Persons to be deleted.
        /// </param>
        public Request(List<Guid> ids)
        {
            ArgumentNullException.ThrowIfNull(ids);

            Ids = ids;
        }

        /// <summary>
        /// List of the primary key identifier of the Persons to be deleted.
        /// </summary>
        public List<Guid> Ids { get; }
    }

    /// <summary>
    /// The result returned by DeletePerson.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of the primary key identifiers of Persons for which the delete command failed.
        /// </summary>
        public List<Guid>? NotDeletedIds { get; init; }
    }
}
