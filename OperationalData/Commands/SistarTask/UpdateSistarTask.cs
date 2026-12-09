using Opcenter.Sdk.OperationalData.Entitys.Types.SistarTask_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.SistarTask;

/// <summary>
/// Updates the values of selected Parameters of the Sistar Task whose identifier is specified as input of the
/// command. The command checks if the Task identified by the value of the Id command input exists, if not
/// error -13002 is returned. The Task Parameters are updated through a call to UpdateTask commands. If the
/// command call fails, error -13004 is returned.
/// </summary>
[OpcenterApp(OpcenterApps.SistarTask)]
public sealed class UpdateSistarTask
    : AppCommandBase<UpdateSistarTask, UpdateSistarTask.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateSistarTask(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateSistarTask.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Task.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Task.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The value of a correlation id between Task in MES and batch in MRAUMAT/SISTAR. Maximum length: Max
        /// </summary>
        public string? MESBatchId { get; init; }

        /// <summary>
        /// The name assigned to the Site. Maximum length: Max
        /// </summary>
        public string? SiteName { get; init; }

        /// <summary>
        /// The unique identifier of the Site.
        /// </summary>
        public int? SiteNo { get; init; }

        /// <summary>
        /// The name assigned to the Area. Maximum length: Max
        /// </summary>
        public string? AreaName { get; init; }

        /// <summary>
        /// The unique identifier of the Area.
        /// </summary>
        public int? AreaNo { get; init; }

        /// <summary>
        /// The name assigned to the Recipe Category. Maximum length: Max
        /// </summary>
        public string? RecCatName { get; init; }

        /// <summary>
        /// The unique identifier of the Recipe Category.
        /// </summary>
        public int? RecCatNo { get; init; }

        /// <summary>
        /// The name assigned to the Recipe. Maximum length: Max
        /// </summary>
        public string? RecipeName { get; init; }

        /// <summary>
        /// The unique identifier of the Recipe.
        /// </summary>
        public int? RecipeNo { get; init; }

        /// <summary>
        /// The unique identifier of the Batch.
        /// </summary>
        public int? BatchNo { get; init; }

        /// <summary>
        /// The unique identifier of the Order.
        /// </summary>
        public int? OrderNo { get; init; }

        /// <summary>
        /// The value for the year property in the automation system.
        /// </summary>
        public int? Year { get; init; }

        /// <summary>
        /// The name assigned to the line. Maximum length: Max
        /// </summary>
        public string? LineName { get; init; }

        /// <summary>
        /// The unique identifier of the line.
        /// </summary>
        public int? LineNo { get; init; }

        /// <summary>
        /// The name assigend to the batch Product. Maximum length: Max
        /// </summary>
        public string? ProductName { get; init; }

        /// <summary>
        /// The unique identifier of the Batch Product.
        /// </summary>
        public long? ProductId { get; init; }

        /// <summary>
        /// The quantity produced by the Batch.
        /// </summary>
        public decimal? Size { get; init; }

        /// <summary>
        /// The time at which the Batch has been created.
        /// </summary>
        public DateTimeOffset? CreationTime { get; init; }

        /// <summary>
        /// The time at which the Batch has been last modified.
        /// </summary>
        public DateTimeOffset? LastModificationTime { get; init; }

        /// <summary>
        /// The time at which the Batch has started.
        /// </summary>
        public DateTimeOffset? ActualStartTime { get; init; }

        /// <summary>
        /// The time at which the Batch has been completed.
        /// </summary>
        public DateTimeOffset? ActualEndTime { get; init; }

        /// <summary>
        /// The value of the status of the Batch in the automation system. Maximum length: Max
        /// </summary>
        public string? BatchStatus { get; init; }

        /// <summary>
        /// List of Batch Parameters to be used to update corresponding Sistar Task Parameters.
        /// </summary>
        public List<SistarTaskGetParameter>? Parameters { get; init; }
    }
}
