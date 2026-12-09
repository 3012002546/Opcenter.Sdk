namespace Opcenter.Sdk.MasterData.Commands.Automation;

/// <summary>
/// Sets the status of the Automation Node Type to Approved so that the Automation Node Type can be activated
/// to the Automation Gateway Server.
/// </summary>
[OpcenterApp(OpcenterApps.Automation)]
public sealed class ApproveAutomationNodeType
    : AppCommandBase<ApproveAutomationNodeType, ApproveAutomationNodeType.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ApproveAutomationNodeType(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ApproveAutomationNodeType.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Automation Node Type to be approved.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Automation Node Type to be approved.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// True if the related instances will be approved
        /// </summary>
        public bool? ApproveInstances { get; init; }
    }
}
