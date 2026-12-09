namespace Opcenter.Sdk.MasterData.Commands.Task;

/// <summary>
/// Sets a Task Definition revision to Current.
/// </summary>
[OpcenterApp(OpcenterApps.Task)]
public sealed class SetTaskDefinitionRevisionCurrent
    : AppCommandBase<SetTaskDefinitionRevisionCurrent, SetTaskDefinitionRevisionCurrent.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetTaskDefinitionRevisionCurrent(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetTaskDefinitionRevisionCurrent.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Task Definition.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Task Definition.
        /// </summary>
        public Guid Id { get; }
    }
}
