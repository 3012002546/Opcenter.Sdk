namespace Opcenter.Sdk.OperationalData.Commands.Task;

/// <summary>
/// Sets the status of a Task, checking the validity of the transition.
/// </summary>
[OpcenterApp(OpcenterApps.Task)]
public sealed class SetTaskStatus
    : AppCommandBase<SetTaskStatus, SetTaskStatus.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetTaskStatus(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetTaskStatus.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Task Status.
        /// </param>
        /// <param name="verb">
        /// Defines the action to change the Status of the Task. Maximum length: 255
        /// </param>
        public Request(Guid id, string verb)
        {
            ArgumentNullException.ThrowIfNull(verb);

            Id = id;
            Verb = verb;
        }

        /// <summary>
        /// The primary key identifier of the Task Status.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// Defines the action to change the Status of the Task. Maximum length: 255
        /// </summary>
        public string Verb { get; }

        /// <summary>
        /// The unique identifier of the chain in which the command was called.
        /// </summary>
        public Guid? ChainId { get; init; }
    }
}
