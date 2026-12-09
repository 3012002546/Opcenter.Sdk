using Opcenter.Sdk.MasterData.Entitys.Types.TSK_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.MaterialIssuing;

/// <summary>
/// Creates a new Consumption Task Definition. The command may return the following error codes:
/// </summary>
[OpcenterApp(OpcenterApps.MaterialIssuing)]
public sealed class CreateConsumptionTaskDefinition
    : AppCommandBase<CreateConsumptionTaskDefinition, CreateConsumptionTaskDefinition.Request, CreateConsumptionTaskDefinition.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateConsumptionTaskDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateConsumptionTaskDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the Consumption Task Definition. Maximum length: 255
        /// </param>
        /// <param name="taskTypeNId">
        /// The Natural Identifier of the Task Type, used to create the Consumption Task Definition Maximum
        /// length: 255
        /// </param>
        /// <param name="revision">
        /// The revision of the Consumption Task Definition. Maximum length: 128.
        /// </param>
        /// <param name="taskParameters">
        /// A list of task parameters. If the list contains parameter data, the corresponding parameters will
        /// be automatically created upon Task Definition creation.
        /// </param>
        public Request(
            string nId,
            string taskTypeNId,
            string revision,
            List<Opcenter.Sdk.MasterData.Entitys.Types.TSK_MS.Contracts.TaskDefinitionParameterParameterType> taskParameters)
        {
            ArgumentNullException.ThrowIfNull(nId);
            ArgumentNullException.ThrowIfNull(taskTypeNId);
            ArgumentNullException.ThrowIfNull(revision);
            ArgumentNullException.ThrowIfNull(taskParameters);

            NId = nId;
            TaskTypeNId = taskTypeNId;
            Revision = revision;
            TaskParameters = taskParameters;
        }

        /// <summary>
        /// The natural key identifier of the Consumption Task Definition. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name assigned to the Consumption Task Definition. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Consumption Task Definition. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The Natural Identifier of the Task Type, used to create the Consumption Task Definition Maximum
        /// length: 255
        /// </summary>
        public string TaskTypeNId { get; }

        /// <summary>
        /// The revision of the Consumption Task Definition. Maximum length: 128.
        /// </summary>
        public string Revision { get; }

        /// <summary>
        /// A list of task parameters. If the list contains parameter data, the corresponding parameters will
        /// be automatically created upon Task Definition creation.
        /// </summary>
        public List<TaskDefinitionParameterParameterType> TaskParameters { get; }
    }

    /// <summary>
    /// The result returned by CreateConsumptionTaskDefinition.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Consumption Task Definition.
        /// </summary>
        public Guid? TaskDefinitionId { get; init; }
    }
}
