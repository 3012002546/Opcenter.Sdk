using Opcenter.Sdk.OperationalData.Entitys.Types.TSK_OP.Contracts;
using Opcenter.Sdk.OperationalData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.SistarTask;

/// <summary>
/// Updates one or more properties of an existing Task.
/// </summary>
[OpcenterApp(OpcenterApps.SistarTask)]
public sealed class UpdateTask
    : AppCommandBase<UpdateTask, UpdateTask.Request, UpdateTask.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateTask(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateTask.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Task to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Task to be updated.
        /// </summary>
        public Guid Id { get; }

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
        /// The value of the Error Count to be set.
        /// </summary>
        public int? ErrorCount { get; init; }

        /// <summary>
        /// The natural key identifier of the Status of the Task. Maximum length: 255
        /// </summary>
        public string? StatusNId { get; init; }

        /// <summary>
        /// Data that identifies a task within a Task Flow.
        /// </summary>
        public TaskFlowParameterType? TaskFlow { get; init; }

        /// <summary>
        /// Defines if the Task can be skipped.
        /// </summary>
        public bool? IsSkippable { get; init; }

        /// <summary>
        /// List of Parameters to be added to the Task.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.TSK_MS.Contracts.TaskDefinitionParameterParameterType>? Parameters { get; init; }

        /// <summary>
        /// List of values for the Parameters to be set for the Task.
        /// </summary>
        public List<ParameterValueParameterType>? ParameterValues { get; init; }

        /// <summary>
        /// The natural key identifier of the related Equipment. Maximum length: 255
        /// </summary>
        public string? EquipmentNId { get; init; }
    }

    /// <summary>
    /// The result returned by UpdateTask.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of the primary key identifiers of the added Parameters.
        /// </summary>
        public List<Guid>? ParameterIds { get; init; }
    }
}
