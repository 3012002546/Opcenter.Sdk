namespace Opcenter.Sdk.MasterData.Commands.Automation;

/// <summary>
/// Reverts the selected Automation Node Instance to the activated version.
/// </summary>
[OpcenterApp(OpcenterApps.Automation)]
public sealed class RevertAutomationNodeInstance
    : AppCommandBase<RevertAutomationNodeInstance, RevertAutomationNodeInstance.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public RevertAutomationNodeInstance(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for RevertAutomationNodeInstance.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Automation Node Instance to be reverted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Automation Node Instance to be reverted.
        /// </summary>
        public Guid Id { get; }
    }
}
