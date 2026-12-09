namespace Opcenter.Sdk.MasterData.Commands.Personnel;

/// <summary>
/// Manage the association between one or more PersonTags to a list Person. A flag on each PersonTag is used
/// to decide if the association with each Person in input must be added or removed.
/// </summary>
[OpcenterApp(OpcenterApps.Personnel)]
public sealed class ManageSegregationTagsToPersonsAssociation
    : AppCommandBase<ManageSegregationTagsToPersonsAssociation, ManageSegregationTagsToPersonsAssociation.Request, ManageSegregationTagsToPersonsAssociation.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ManageSegregationTagsToPersonsAssociation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ManageSegregationTagsToPersonsAssociation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="personIds">
        /// The list of primary key identifiers of the Persons.
        /// </param>
        /// <param name="personSegregationTagsToAdd">
        /// The List of PersonTag to be added to the List of Persons.
        /// </param>
        /// <param name="personSegregationTagsToRemove">
        /// The List of PersonTag to be removed from the List of Persons.
        /// </param>
        public Request(
            List<Guid> personIds,
            List<string> personSegregationTagsToAdd,
            List<string> personSegregationTagsToRemove)
        {
            ArgumentNullException.ThrowIfNull(personIds);
            ArgumentNullException.ThrowIfNull(personSegregationTagsToAdd);
            ArgumentNullException.ThrowIfNull(personSegregationTagsToRemove);

            PersonIds = personIds;
            PersonSegregationTagsToAdd = personSegregationTagsToAdd;
            PersonSegregationTagsToRemove = personSegregationTagsToRemove;
        }

        /// <summary>
        /// The list of primary key identifiers of the Persons.
        /// </summary>
        public List<Guid> PersonIds { get; }

        /// <summary>
        /// The List of PersonTag to be added to the List of Persons.
        /// </summary>
        public List<string> PersonSegregationTagsToAdd { get; }

        /// <summary>
        /// The List of PersonTag to be removed from the List of Persons.
        /// </summary>
        public List<string> PersonSegregationTagsToRemove { get; }
    }

    /// <summary>
    /// The result returned by ManageSegregationTagsToPersonsAssociation.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of Error occured when creating or removing an association between Persons and Segregation
        /// Tags.
        /// </summary>
        public List<string>? FailureList { get; init; }
    }
}
