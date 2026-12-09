namespace Opcenter.Sdk.MasterData.Commands.Automation;

/// <summary>
/// Removes the read-only setting from the Automation Node Type by setting the attribute IsLocked to False.
/// </summary>
[OpcenterApp(OpcenterApps.Automation)]
public sealed class UnfreezeAutomationNodeType
    : AppCommandBase<UnfreezeAutomationNodeType, UnfreezeAutomationNodeType.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UnfreezeAutomationNodeType(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UnfreezeAutomationNodeType.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Automation Node Type.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Automation Node Type.
        /// </summary>
        public Guid Id { get; }
    }
}
