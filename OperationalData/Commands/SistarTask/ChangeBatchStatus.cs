using Opcenter.Sdk.OperationalData.Entitys.Types.SistarDriver.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.SistarTask;

/// <summary>
/// Calls the ChangeBatchStatusRequest command provided by SistarDriver Functional Block, to request the
/// status change of a Batch using the values set in the Parameters of the Task set as input of the command.
/// The command checks if the Task identified by the value of the Id command input exists, if not error -13002
/// is returned.
/// </summary>
[OpcenterApp(OpcenterApps.SistarTask)]
public sealed class ChangeBatchStatus
    : AppCommandBase<ChangeBatchStatus, ChangeBatchStatus.Request, ChangeBatchStatus.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ChangeBatchStatus(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ChangeBatchStatus.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Task.
        /// </param>
        /// <param name="batchStatus">
        /// The status to be set.
        /// </param>
        public Request(Guid id, BatchStatus batchStatus)
        {
            Id = id;
            BatchStatus = batchStatus;
        }

        /// <summary>
        /// The primary key identifier of the Task.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The unique identifier of the Message which can be optionally used to send the request to change
        /// the status of the Batch. Maximum length: Max
        /// </summary>
        public string? MessageId { get; init; }

        /// <summary>
        /// The status to be set.
        /// </summary>
        public BatchStatus BatchStatus { get; }
    }

    /// <summary>
    /// The result returned by ChangeBatchStatus.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// An optional message which notify about the result of the request. Maximum length: Max
        /// </summary>
        public string? RequestOutcome { get; init; }
    }
}
