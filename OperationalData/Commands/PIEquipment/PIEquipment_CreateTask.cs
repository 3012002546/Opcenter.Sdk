using Opcenter.Sdk.OperationalData.Entitys.Types.TSK_OP.Contracts;
using Opcenter.Sdk.OperationalData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.PIEquipment;

/// <summary>
/// Creates a Task.
/// </summary>
[OpcenterApp(OpcenterApps.PIEquipment)]
public sealed class PIEquipment_CreateTask
    : AppCommandBase<PIEquipment_CreateTask, PIEquipment_CreateTask.Request, PIEquipment_CreateTask.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public PIEquipment_CreateTask(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for PIEquipment_CreateTask.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the Task. Use the special character "\u0091" to specify the
        /// identifier for the numbering pattern eg. "\u0091MyPatternNId". Maximum length: 255
        /// </param>
        /// <param name="taskDefinitionNId">
        /// The natural key identifier of the Task Definition. Maximum length: 255
        /// </param>
        public Request(string nId, string taskDefinitionNId)
        {
            ArgumentNullException.ThrowIfNull(nId);
            ArgumentNullException.ThrowIfNull(taskDefinitionNId);

            NId = nId;
            TaskDefinitionNId = taskDefinitionNId;
        }

        /// <summary>
        /// The natural key identifier of the Task. Use the special character "\u0091" to specify the
        /// identifier for the numbering pattern eg. "\u0091MyPatternNId". Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name assigned to the Task. Use the special character "\u0091" to specify the identifier for
        /// the numbering pattern eg. "\u0091MyPatternName". Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Task. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The natural key identifier of the Task Definition. Maximum length: 255
        /// </summary>
        public string TaskDefinitionNId { get; }

        /// <summary>
        /// The revision of the Task Definition. Maximum length: 128.
        /// </summary>
        public string? TaskDefinitionRevision { get; init; }

        /// <summary>
        /// Defines if the Task can be skipped.
        /// </summary>
        public bool? IsSkippable { get; init; }

        /// <summary>
        /// Data that identifies a task within a Task Flow.
        /// </summary>
        public TaskFlowParameterType? TaskFlow { get; init; }

        /// <summary>
        /// List of values to be assigned to the Parameters.
        /// </summary>
        public List<ParameterValueParameterType>? ParameterValues { get; init; }

        /// <summary>
        /// Contains the actual values for a Task Context User Field.
        /// </summary>
        public List<ContainerUserFieldParameterType>? ContextUserFieldValues { get; init; }

        /// <summary>
        /// The unique identifier of the chain in which the command was called.
        /// </summary>
        public Guid? ChainId { get; init; }

        /// <summary>
        /// The natural key identifier of the related Equipment. Maximum length: 255
        /// </summary>
        public string? EquipmentNId { get; init; }
    }

    /// <summary>
    /// The result returned by PIEquipment_CreateTask.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the Task created.
        /// </summary>
        public Guid? TaskId { get; init; }
    }
}
