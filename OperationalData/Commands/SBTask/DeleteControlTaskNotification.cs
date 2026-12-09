namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// Removes a record from the ControlTaskNotification entity table.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class DeleteControlTaskNotification
    : AppCommandBase<DeleteControlTaskNotification, DeleteControlTaskNotification.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteControlTaskNotification(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteControlTaskNotification.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The identifier of the record of the ControlTaskNotification entity that has to be deleted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The identifier of the record of the ControlTaskNotification entity that has to be deleted.
        /// </summary>
        public Guid Id { get; }
    }
}
