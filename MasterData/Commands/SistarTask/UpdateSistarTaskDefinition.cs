namespace Opcenter.Sdk.MasterData.Commands.SistarTask;

/// <summary>
/// Updates the details of the given Sistar Task Definition. If the given Task Definition does not exist,
/// error -12901 is returned. The command automatically adds the following list of default Parameters to the
/// Task Definition - in case they are missing, or updates their value according to the corresponding input
/// fields. Parameters are all created with direction equal to Input/Output and can be divided into three
/// different groups: First group: Engineering Parameters; the value given to this set of Parameters allow to
/// uniquely identify a Recipe in the Braumat/Sistart Batch system:
/// </summary>
[OpcenterApp(OpcenterApps.SistarTask)]
public sealed class UpdateSistarTaskDefinition
    : AppCommandBase<UpdateSistarTaskDefinition, UpdateSistarTaskDefinition.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateSistarTaskDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateSistarTaskDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Task Definition.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The identifier of the Site in the Batch system.
        /// </summary>
        public int? SiteNo { get; init; }

        /// <summary>
        /// The name of the Site. Maximum length: 255
        /// </summary>
        public string? SiteName { get; init; }

        /// <summary>
        /// The identifier of the Area in the Batch system.
        /// </summary>
        public int? AreaNo { get; init; }

        /// <summary>
        /// The name of the Area. Maximum length: 255
        /// </summary>
        public string? AreaName { get; init; }

        /// <summary>
        /// The identifier of the Recipe Category in the Batch system.
        /// </summary>
        public int? RecCatNo { get; init; }

        /// <summary>
        /// The name of the Recipe Category. Maximum length: 255
        /// </summary>
        public string? RecCatName { get; init; }

        /// <summary>
        /// The identifier of the Recipe in the Batch system.
        /// </summary>
        public int? RecipeNo { get; init; }

        /// <summary>
        /// The name of the Recipe. Maximum length: 255
        /// </summary>
        public string? RecipeName { get; init; }

        /// <summary>
        /// The default value for the Batch size.
        /// </summary>
        public decimal? Size { get; init; }

        /// <summary>
        /// The identifier of the default Line in the Batch system.
        /// </summary>
        public int? LineNo { get; init; }

        /// <summary>
        /// The name of the default Line. Maximum length: 255
        /// </summary>
        public string? LineName { get; init; }

        /// <summary>
        /// The identifier of the default Product in the Batch system.
        /// </summary>
        public long? ProductId { get; init; }

        /// <summary>
        /// The name of the default Product. Maximum length: 255
        /// </summary>
        public string? ProductName { get; init; }

        /// <summary>
        /// UTC value of the Batch Planned Start Time, when BatchStartMode is set equal to "StartTime" or
        /// "StartTimeAuto".
        /// </summary>
        public DateTimeOffset? PlannedStartTime { get; init; }

        /// <summary>
        /// The primary key identifier of the Task Definition.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The name assigned to the Task Definition. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Task Definition. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// TRUE to automatically create a set of two standard task definition parameters (one to model the
        /// actual value, one to model the set point) for each BRAUMAT/Sistar Recipe Category Parameter. FALSE
        /// otherwise.
        /// </summary>
        public bool? ImportAllCategoryParameters { get; init; }
    }
}
