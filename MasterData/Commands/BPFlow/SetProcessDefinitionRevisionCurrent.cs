namespace Opcenter.Sdk.MasterData.Commands.BPFlow;

/// <summary>
/// Sets a Process Definition revision to Current.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class SetProcessDefinitionRevisionCurrent
    : AppCommandBase<SetProcessDefinitionRevisionCurrent, SetProcessDefinitionRevisionCurrent.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetProcessDefinitionRevisionCurrent(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetProcessDefinitionRevisionCurrent.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Process Definition to be set to current.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Process Definition to be set to current.
        /// </summary>
        public Guid Id { get; }
    }
}
