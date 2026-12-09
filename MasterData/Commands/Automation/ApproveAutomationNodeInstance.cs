namespace Opcenter.Sdk.MasterData.Commands.Automation;

/// <summary>
/// Sets the status of the Automation Node Instance to Approved so that the Automation Node Instance can be
/// activated to the Automation Gateway Server.
/// </summary>
[OpcenterApp(OpcenterApps.Automation)]
public sealed class ApproveAutomationNodeInstance
    : AppCommandBase<ApproveAutomationNodeInstance, ApproveAutomationNodeInstance.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ApproveAutomationNodeInstance(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ApproveAutomationNodeInstance.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Automation Node Instance.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Automation Node Instance.
        /// </summary>
        public Guid Id { get; }
    }
}
