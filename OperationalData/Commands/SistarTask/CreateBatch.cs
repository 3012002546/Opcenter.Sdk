namespace Opcenter.Sdk.OperationalData.Commands.SistarTask;

/// <summary>
/// Calls the CreateBatchRequest command provided by SistarDriver Functional Block, to request the creation of
/// a new Batch using the values set in the Parameters of the Task set as input of the command. The command
/// performs the following checks:
/// </summary>
[OpcenterApp(OpcenterApps.SistarTask)]
public sealed class CreateBatch
    : AppCommandBase<CreateBatch, CreateBatch.Request, CreateBatch.Response>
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
        /// The primary key identifier of the Task.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Task.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The unique identifier of the Message which can be optionally used to send the request to create a
        /// new Batch. Maximum length: Max
        /// </summary>
        public string? MessageId { get; init; }
    }

    /// <summary>
    /// The result returned by CreateBatch.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// An optional message which notify about the result of therequest. Maximum length: Max
        /// </summary>
        public string? RequestOutcome { get; init; }
    }
}
