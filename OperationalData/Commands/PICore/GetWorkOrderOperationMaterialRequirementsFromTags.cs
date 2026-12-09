namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Returns, from a Task, the list Ids of its Work Order Operation Material Requirements which have a
/// Requirement Tag matching any value of list of Requirement Tag values passed as argument.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class GetWorkOrderOperationMaterialRequirementsFromTags
    : AppCommandBase<GetWorkOrderOperationMaterialRequirementsFromTags, GetWorkOrderOperationMaterialRequirementsFromTags.Request, GetWorkOrderOperationMaterialRequirementsFromTags.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public GetWorkOrderOperationMaterialRequirementsFromTags(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for GetWorkOrderOperationMaterialRequirementsFromTags.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="taskNId">
        /// The natural key identifier of the Task. Maximum length: 255
        /// </param>
        /// <param name="materialTags">
        /// List of Requirement Tag values to filter the Material Requirement Tags of the Work Order Operation
        /// related to the given Task
        /// </param>
        public Request(string taskNId, List<string> materialTags)
        {
            ArgumentNullException.ThrowIfNull(taskNId);
            ArgumentNullException.ThrowIfNull(materialTags);

            TaskNId = taskNId;
            MaterialTags = materialTags;
        }

        /// <summary>
        /// The natural key identifier of the Task. Maximum length: 255
        /// </summary>
        public string TaskNId { get; }

        /// <summary>
        /// List of Requirement Tag values to filter the Material Requirement Tags of the Work Order Operation
        /// related to the given Task
        /// </summary>
        public List<string> MaterialTags { get; }

        /// <summary>
        /// Separator used to delimitate values inside property Requirement Tag of Work Order Operation
        /// Material Requirements to filters on Maximum length: 1
        /// </summary>
        public string? TagSeparator { get; init; }
    }

    /// <summary>
    /// The result returned by GetWorkOrderOperationMaterialRequirementsFromTags.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of the Work Order Operation Material Requirements related to the Task, and filtered by
        /// tags.
        /// </summary>
        public List<Guid>? WorkOrderOperationMaterialRequirements { get; init; }
    }
}
