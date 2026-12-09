namespace Opcenter.Sdk.MasterData.Commands.Personnel;

/// <summary>
/// Removes the association between one or more Persons and Person Group.
/// </summary>
[OpcenterApp(OpcenterApps.Personnel)]
public sealed class DisassociatePersonsFromPersonGroup
    : AppCommandBase<DisassociatePersonsFromPersonGroup, DisassociatePersonsFromPersonGroup.Request, DisassociatePersonsFromPersonGroup.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DisassociatePersonsFromPersonGroup(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DisassociatePersonsFromPersonGroup.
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
        /// List of primary key identifiers of the Persons to be disassociated from the Person Group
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
        /// List of primary key identifiers of the Persons to be disassociated from the Person Group
        /// </summary>
        public List<Guid> PersonIds { get; }
    }

    /// <summary>
    /// The result returned by DisassociatePersonsFromPersonGroup.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of primary key identifiers of the Persons for which the disassociation from the Person Group
        /// failed.
        /// </summary>
        public List<string>? FailureList { get; init; }
    }
}
