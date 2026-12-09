namespace Opcenter.Sdk.OperationalData.Commands.Task;

/// <summary>
/// Sets the status of the Task, without checking the validity of the transition.
/// </summary>
[OpcenterApp(OpcenterApps.Task)]
public sealed class ForceTaskStatus
    : AppCommandBase<ForceTaskStatus, ForceTaskStatus.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ForceTaskStatus(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ForceTaskStatus.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Task Status.
        /// </param>
        /// <param name="statusNId">
        /// The natural key identifier of new Status to be assigned to the Task. Maximum length: 255
        /// </param>
        public Request(Guid id, string statusNId)
        {
            ArgumentNullException.ThrowIfNull(statusNId);

            Id = id;
            StatusNId = statusNId;
        }

        /// <summary>
        /// The primary key identifier of the Task Status.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The natural key identifier of new Status to be assigned to the Task. Maximum length: 255
        /// </summary>
        public string StatusNId { get; }

        /// <summary>
        /// FOR INTERNAL USE ONLY Maximum length: 255
        /// </summary>
        public string? UserName { get; init; }

        /// <summary>
        /// The unique identifier of the chain in which the command was called.
        /// </summary>
        public Guid? ChainId { get; init; }
    }
}
