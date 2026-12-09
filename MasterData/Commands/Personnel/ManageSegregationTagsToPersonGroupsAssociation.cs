namespace Opcenter.Sdk.MasterData.Commands.Personnel;

/// <summary>
/// Manage the association between one or more PersonTags to a list PersonGroup. A flag on each PersonGroupTag
/// is used to decide if the association with each PersonGroup in input must be added or removed.
/// </summary>
[OpcenterApp(OpcenterApps.Personnel)]
public sealed class ManageSegregationTagsToPersonGroupsAssociation
    : AppCommandBase<ManageSegregationTagsToPersonGroupsAssociation, ManageSegregationTagsToPersonGroupsAssociation.Request, ManageSegregationTagsToPersonGroupsAssociation.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ManageSegregationTagsToPersonGroupsAssociation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ManageSegregationTagsToPersonGroupsAssociation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="personGroupIds">
        /// The list of primary key identifiers of the Person Groups.
        /// </param>
        /// <param name="personGroupSegregationTagsToAdd">
        /// The List of PersonGroupSegregationTag to be added to the List of Person Groups.
        /// </param>
        /// <param name="personGroupSegregationTagsToRemove">
        /// The List of PersonGroupTag to be removed from the List of Person Groups.
        /// </param>
        public Request(
            List<Guid> personGroupIds,
            List<string> personGroupSegregationTagsToAdd,
            List<string> personGroupSegregationTagsToRemove)
        {
            ArgumentNullException.ThrowIfNull(personGroupIds);
            ArgumentNullException.ThrowIfNull(personGroupSegregationTagsToAdd);
            ArgumentNullException.ThrowIfNull(personGroupSegregationTagsToRemove);

            PersonGroupIds = personGroupIds;
            PersonGroupSegregationTagsToAdd = personGroupSegregationTagsToAdd;
            PersonGroupSegregationTagsToRemove = personGroupSegregationTagsToRemove;
        }

        /// <summary>
        /// The list of primary key identifiers of the Person Groups.
        /// </summary>
        public List<Guid> PersonGroupIds { get; }

        /// <summary>
        /// The List of PersonGroupSegregationTag to be added to the List of Person Groups.
        /// </summary>
        public List<string> PersonGroupSegregationTagsToAdd { get; }

        /// <summary>
        /// The List of PersonGroupTag to be removed from the List of Person Groups.
        /// </summary>
        public List<string> PersonGroupSegregationTagsToRemove { get; }
    }

    /// <summary>
    /// The result returned by ManageSegregationTagsToPersonGroupsAssociation.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of Error occured when creating or removing an association between PersonGroups and
        /// PersonGroupSegregationTags.
        /// </summary>
        public List<string>? FailureList { get; init; }
    }
}
