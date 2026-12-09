namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// On the basis of the SBTask Guid, retrieves the necessary data in order to call the CreateBatchRequest
/// command.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class CreateBatch
    : AppCommandBase<CreateBatch, CreateBatch.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateBatch(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateBatch.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The identifier of the batch that has to be created.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The identifier of the batch that has to be created.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The unique identifier of the message used to request the execution of an action to the control
        /// system. Maximum length: 255
        /// </summary>
        public string? MessageId { get; init; }
    }
}
