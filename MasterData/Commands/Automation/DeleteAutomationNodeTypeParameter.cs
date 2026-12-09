namespace Opcenter.Sdk.MasterData.Commands.Automation;

/// <summary>
/// Deletes an automation parameter of a Automation Node Type.
/// </summary>
[OpcenterApp(OpcenterApps.Automation)]
public sealed class DeleteAutomationNodeTypeParameter
    : AppCommandBase<DeleteAutomationNodeTypeParameter, DeleteAutomationNodeTypeParameter.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteAutomationNodeTypeParameter(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteAutomationNodeTypeParameter.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Automation Node Type Parameter to be deleted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Automation Node Type Parameter to be deleted.
        /// </summary>
        public Guid Id { get; }
    }
}
