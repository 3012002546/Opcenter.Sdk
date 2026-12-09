namespace Opcenter.Sdk.MasterData.Commands.Automation;

/// <summary>
/// Deletes an Automation Node Instance.
/// </summary>
[OpcenterApp(OpcenterApps.Automation)]
public sealed class DeleteAutomationNodeInstance
    : AppCommandBase<DeleteAutomationNodeInstance, DeleteAutomationNodeInstance.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteAutomationNodeInstance(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteAutomationNodeInstance.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Automation Node Instance to be deleted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Automation Node Instance to be deleted.
        /// </summary>
        public Guid Id { get; }
    }
}
