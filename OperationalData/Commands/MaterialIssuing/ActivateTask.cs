namespace Opcenter.Sdk.OperationalData.Commands.MaterialIssuing;

/// <summary>
/// Applies the verb Activate to the Task, firing the ActionOnTaskRequested event.
/// </summary>
[OpcenterApp(OpcenterApps.MaterialIssuing)]
public sealed class ActivateTask
    : AppCommandBase<ActivateTask, ActivateTask.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ActivateTask(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ActivateTask.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Task.
        /// </param>
        /// <param name="user">
        /// The name of the User requesting the operation. Maximum length: 255
        /// </param>
        public Request(Guid id, string user)
        {
            ArgumentNullException.ThrowIfNull(user);

            Id = id;
            User = user;
        }

        /// <summary>
        /// The primary key identifier of the Task.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The name of the User requesting the operation. Maximum length: 255
        /// </summary>
        public string User { get; }

        /// <summary>
        /// The unique identifier of the chain in which the command was called.
        /// </summary>
        public Guid? ChainId { get; init; }
    }
}
