namespace Opcenter.Sdk.MasterData.Commands.Automation;

/// <summary>
/// Deletes an Automation Node Type entity. Using this command, any Automation Node Instances present will be
/// updated one by one, with no optimizations in terms of performance. This command should be used instead of
/// DeleteAutomationNodeType, if any of the aforementioned Automation Node Instances linked to the Automation
/// Node Type must be submitted in the same transaction.
/// </summary>
[OpcenterApp(OpcenterApps.Automation)]
public sealed class DeleteAutomationNodeTypeAndSingleInstances
    : AppCommandBase<DeleteAutomationNodeTypeAndSingleInstances, DeleteAutomationNodeTypeAndSingleInstances.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteAutomationNodeTypeAndSingleInstances(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteAutomationNodeTypeAndSingleInstances.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Automation Node Type to be deleted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Automation Node Type to be deleted.
        /// </summary>
        public Guid Id { get; }
    }
}
