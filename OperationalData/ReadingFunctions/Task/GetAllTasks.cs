using Opcenter.Sdk.OperationalData.Entitys.Types.Task.Contracts;
using Opcenter.Sdk.OperationalData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.OperationalData.ReadingFunctions.Task;

/// <summary>
/// Retrieves all Tasks to be managed for a specific Input UserFieldNId and UserFieldValue.
/// </summary>
[OpcenterApp(OpcenterApps.Task)]
public sealed class GetAllTasks
    : ReadingFunctionBase<GetAllTasks, GetAllTasks.Request, GetAllTasks.Response>
{
    private GetAllTasks()
    {
    }

    /// <summary>
    /// Input parameters for GetAllTasks.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="taskContextUserFieldValues">
        /// List of all the UserFieldNId and UserFieldValue.
        /// </param>
        public Request(
            List<Opcenter.Sdk.OperationalData.Entitys.Types.UDM_RF.Contracts.UserFieldValueParameterType> taskContextUserFieldValues)
        {
            ArgumentNullException.ThrowIfNull(taskContextUserFieldValues);

            TaskContextUserFieldValues = taskContextUserFieldValues;
        }

        /// <summary>
        /// Natural identifier of the Equipment Configuration. Maximum length: 255
        /// </summary>
        public string? EquipmentNId { get; init; }

        /// <summary>
        /// Unique identifier of the Task Component.
        /// </summary>
        public Guid? TaskId { get; init; }

        /// <summary>
        /// List of all the UserFieldNId and UserFieldValue.
        /// </summary>
        public List<UserFieldValueParameterType> TaskContextUserFieldValues { get; }
    }

    /// <summary>
    /// One record returned by GetAllTasks.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// Unique identifier of the Task Component.
        /// </summary>
        public Guid? Id { get; init; }

        /// <summary>
        /// Date and time when the Task Component was created.
        /// </summary>
        public DateTimeOffset? CreatedOn { get; init; }

        /// <summary>
        /// Date and time when the Task Component was updated.
        /// </summary>
        public DateTimeOffset? LastUpdatedOn { get; init; }

        /// <summary>
        /// Natural identifier of the Task Component. Maximum length: 255
        /// </summary>
        public string? NId { get; init; }

        /// <summary>
        /// Name of the Task Component. Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Description of the Task Component. Maximum length: 255
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// Natural identifier of the Task Type. Maximum length: 255
        /// </summary>
        public string? TaskTypeNId { get; init; }

        /// <summary>
        /// Name of the Task UI Component. Maximum length: 255
        /// </summary>
        public string? TaskUI { get; init; }

        /// <summary>
        /// Natural identifier of the Task Definition. Maximum length: 255
        /// </summary>
        public string? TaskDefinitionNId { get; init; }

        /// <summary>
        /// Name of the Task Type Icon. Maximum length: 255
        /// </summary>
        public string? TaskTypeIcon { get; init; }

        /// <summary>
        /// Natural identifier of the piece of Equipment. Maximum length: 255
        /// </summary>
        public string? EquipmentNId { get; init; }

        /// <summary>
        /// Status of the task
        /// </summary>
        public StateMachineStatusNIdParameterType? Status { get; init; }

        /// <summary>
        /// Task context of the Task.
        /// </summary>
        public List<TaskContextParameterType>? Contexts { get; init; }
    }
}
