namespace Opcenter.Sdk.MasterData.Commands.MaterialIssuing;

/// <summary>
/// Creates a new Task Definition.
/// </summary>
[OpcenterApp(OpcenterApps.MaterialIssuing)]
public sealed class CreateTaskDefinition
    : AppCommandBase<CreateTaskDefinition, CreateTaskDefinition.Request, CreateTaskDefinition.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateTaskDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateTaskDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the Task Definition. Maximum length: 255
        /// </param>
        /// <param name="taskTypeNId">
        /// The natural key identifier of the Task Type. Maximum length: 255
        /// </param>
        /// <param name="revision">
        /// The revision of the Task Definition. Maximum length: 128.
        /// </param>
        public Request(string nId, string taskTypeNId, string revision)
        {
            ArgumentNullException.ThrowIfNull(nId);
            ArgumentNullException.ThrowIfNull(taskTypeNId);
            ArgumentNullException.ThrowIfNull(revision);

            NId = nId;
            TaskTypeNId = taskTypeNId;
            Revision = revision;
        }

        /// <summary>
        /// The natural key identifier of the Task Definition. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name assigned to the Task Definition. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Task Definition. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The natural key identifier of the Task Type. Maximum length: 255
        /// </summary>
        public string TaskTypeNId { get; }

        /// <summary>
        /// The revision of the Task Definition. Maximum length: 128.
        /// </summary>
        public string Revision { get; }
    }

    /// <summary>
    /// The result returned by CreateTaskDefinition.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Task Definition.
        /// </summary>
        public Guid? TaskDefinitionId { get; init; }
    }
}
