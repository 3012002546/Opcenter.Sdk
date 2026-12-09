namespace Opcenter.Sdk.OperationalData.Commands.Task;

/// <summary>
/// Activates the Tasks for the given Sequence Number within the given Task Flow identifier.
/// </summary>
[OpcenterApp(OpcenterApps.Task)]
public sealed class ActivateSequenceStep
    : AppCommandBase<ActivateSequenceStep, ActivateSequenceStep.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ActivateSequenceStep(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ActivateSequenceStep.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="taskFlow">
        /// The identifier of the Task Flow. Maximum length: 255
        /// </param>
        public Request(string taskFlow)
        {
            ArgumentNullException.ThrowIfNull(taskFlow);

            TaskFlow = taskFlow;
        }

        /// <summary>
        /// The identifier of the Task Flow. Maximum length: 255
        /// </summary>
        public string TaskFlow { get; }

        /// <summary>
        /// The sequence number of the Task.
        /// </summary>
        public int? Sequence { get; init; }

        /// <summary>
        /// The unique identifier of the chain in which the command was called.
        /// </summary>
        public Guid? ChainId { get; init; }
    }
}
