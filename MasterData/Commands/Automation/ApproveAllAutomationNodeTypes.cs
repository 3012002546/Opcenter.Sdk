namespace Opcenter.Sdk.MasterData.Commands.Automation;

/// <summary>
/// Approves all Automation Node Types and related Instances which are in To Be Approved status.
/// </summary>
[OpcenterApp(OpcenterApps.Automation)]
public sealed class ApproveAllAutomationNodeTypes
    : AppCommandBase<ApproveAllAutomationNodeTypes, ApproveAllAutomationNodeTypes.Request, ApproveAllAutomationNodeTypes.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ApproveAllAutomationNodeTypes(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ApproveAllAutomationNodeTypes.
    /// </summary>
    public sealed class Request
    {
    }

    /// <summary>
    /// The result returned by ApproveAllAutomationNodeTypes.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// True if all Automation Node Types and Instances have been approved.
        /// </summary>
        public bool? AreAllEntitiesApproved { get; init; }
    }
}
