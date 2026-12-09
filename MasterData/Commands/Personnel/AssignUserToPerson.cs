namespace Opcenter.Sdk.MasterData.Commands.Personnel;

/// <summary>
/// Associates an UMC user to a Person
/// </summary>
[OpcenterApp(OpcenterApps.Personnel)]
public sealed class AssignUserToPerson
    : AppCommandBase<AssignUserToPerson, AssignUserToPerson.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AssignUserToPerson(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AssignUserToPerson.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="personId">
        /// The primary key identifier of the Person.
        /// </param>
        /// <param name="userName">
        /// Name of the User that is assigned to the Person. Maximum length: 255
        /// </param>
        public Request(Guid personId, string userName)
        {
            ArgumentNullException.ThrowIfNull(userName);

            PersonId = personId;
            UserName = userName;
        }

        /// <summary>
        /// The primary key identifier of the Person.
        /// </summary>
        public Guid PersonId { get; }

        /// <summary>
        /// Name of the User that is assigned to the Person. Maximum length: 255
        /// </summary>
        public string UserName { get; }
    }
}
