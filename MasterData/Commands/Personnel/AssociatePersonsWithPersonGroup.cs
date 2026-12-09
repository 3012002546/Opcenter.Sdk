namespace Opcenter.Sdk.MasterData.Commands.Personnel;

/// <summary>
/// Associates a list of Persons with a PersonGroup.
/// </summary>
[OpcenterApp(OpcenterApps.Personnel)]
public sealed class AssociatePersonsWithPersonGroup
    : AppCommandBase<AssociatePersonsWithPersonGroup, AssociatePersonsWithPersonGroup.Request, AssociatePersonsWithPersonGroup.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AssociatePersonsWithPersonGroup(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AssociatePersonsWithPersonGroup.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="personGroupId">
        /// The primary key identifier of the Person Group.
        /// </param>
        /// <param name="personIds">
        /// List of primary key identifiers of the Persons to be associatet with the Person Group.
        /// </param>
        public Request(Guid personGroupId, List<Guid> personIds)
        {
            ArgumentNullException.ThrowIfNull(personIds);

            PersonGroupId = personGroupId;
            PersonIds = personIds;
        }

        /// <summary>
        /// The primary key identifier of the Person Group.
        /// </summary>
        public Guid PersonGroupId { get; }

        /// <summary>
        /// List of primary key identifiers of the Persons to be associatet with the Person Group.
        /// </summary>
        public List<Guid> PersonIds { get; }
    }

    /// <summary>
    /// The result returned by AssociatePersonsWithPersonGroup.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of primary key identifiers of the Persons for which the association with the Person Group
        /// failed.
        /// </summary>
        public List<string>? FailureList { get; init; }
    }
}
