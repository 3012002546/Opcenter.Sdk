namespace Opcenter.Sdk.MasterData.Commands.Automation;

/// <summary>
/// Reverts the selected Automation Node Type and its instances to the activated version.
/// </summary>
[OpcenterApp(OpcenterApps.Automation)]
public sealed class RevertAutomationNodeType
    : AppCommandBase<RevertAutomationNodeType, RevertAutomationNodeType.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public RevertAutomationNodeType(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for RevertAutomationNodeType.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Automation Node Type to be reverted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Automation Node Type to be reverted.
        /// </summary>
        public Guid Id { get; }
    }
}
