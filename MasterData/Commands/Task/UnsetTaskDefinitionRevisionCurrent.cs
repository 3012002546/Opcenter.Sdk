namespace Opcenter.Sdk.MasterData.Commands.Task;

/// <summary>
/// Removes the setting as Current from a Task Definition revision.
/// </summary>
[OpcenterApp(OpcenterApps.Task)]
public sealed class UnsetTaskDefinitionRevisionCurrent
    : AppCommandBase<UnsetTaskDefinitionRevisionCurrent, UnsetTaskDefinitionRevisionCurrent.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UnsetTaskDefinitionRevisionCurrent(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UnsetTaskDefinitionRevisionCurrent.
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
