namespace Opcenter.Sdk.MasterData.Commands.Personnel;

/// <summary>
/// Removes the association between an UMC user and a Person
/// </summary>
[OpcenterApp(OpcenterApps.Personnel)]
public sealed class UnassignUserFromPerson
    : AppCommandBase<UnassignUserFromPerson, UnassignUserFromPerson.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UnassignUserFromPerson(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UnassignUserFromPerson.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="personId">
        /// The primary key identifier of the Person.
        /// </param>
        public Request(Guid personId)
        {
            PersonId = personId;
        }

        /// <summary>
        /// The primary key identifier of the Person.
        /// </summary>
        public Guid PersonId { get; }
    }
}
