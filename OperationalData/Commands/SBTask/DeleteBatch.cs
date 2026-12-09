namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// On the basis of the SBTask Guid, retrieves the necessary data in order to call the DeleteBatchRequest
/// command.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class DeleteBatch
    : AppCommandBase<DeleteBatch, DeleteBatch.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteBatch(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteBatch.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The identifier of the batch to be deleted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The identifier of the batch to be deleted.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The unique identifier of the message used to request the execution of an action to the control
        /// system. Maximum length: 255
        /// </summary>
        public string? MessageId { get; init; }
    }
}
