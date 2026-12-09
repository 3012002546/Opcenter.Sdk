namespace Opcenter.Sdk.MasterData.Commands.Automation;

/// <summary>
/// Deletes an Automation Channel.
/// </summary>
[OpcenterApp(OpcenterApps.Automation)]
public sealed class DeleteAutomationChannel
    : AppCommandBase<DeleteAutomationChannel, DeleteAutomationChannel.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteAutomationChannel(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteAutomationChannel.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Automation Channel to be deleted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Automation Channel to be deleted.
        /// </summary>
        public Guid Id { get; }
    }
}
