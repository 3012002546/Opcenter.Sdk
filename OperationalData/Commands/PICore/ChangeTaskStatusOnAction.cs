namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// FOR INTERNAL USE ONLY. Changes the Task Status.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class ChangeTaskStatusOnAction
    : AppCommandBase<ChangeTaskStatusOnAction, ChangeTaskStatusOnAction.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ChangeTaskStatusOnAction(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ChangeTaskStatusOnAction.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// -
        /// </param>
        /// <param name="verb">
        /// - Maximum length: 255
        /// </param>
        public Request(Guid id, string verb)
        {
            ArgumentNullException.ThrowIfNull(verb);

            Id = id;
            Verb = verb;
        }

        /// <summary>
        /// -
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string Verb { get; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? User { get; init; }

        /// <summary>
        /// The unique identifier of the chain in which the command was called.
        /// </summary>
        public Guid? ChainId { get; init; }
    }
}
