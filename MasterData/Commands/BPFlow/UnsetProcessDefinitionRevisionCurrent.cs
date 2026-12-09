namespace Opcenter.Sdk.MasterData.Commands.BPFlow;

/// <summary>
/// Removes the setting as Current from a Process Definition revision.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class UnsetProcessDefinitionRevisionCurrent
    : AppCommandBase<UnsetProcessDefinitionRevisionCurrent, UnsetProcessDefinitionRevisionCurrent.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UnsetProcessDefinitionRevisionCurrent(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UnsetProcessDefinitionRevisionCurrent.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Process Definition for which the current flag has to be unset.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Process Definition for which the current flag has to be unset.
        /// </summary>
        public Guid Id { get; }
    }
}
