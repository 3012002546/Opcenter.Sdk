using Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// Receives the notification of a batch deletion from the control system and set the SB Task to Canceled
/// status.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class BatchDeleted
    : AppCommandBase<BatchDeleted, BatchDeleted.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public BatchDeleted(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for BatchDeleted.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="deleteBatchArgs">
        /// Data of the deleted batch retrieved from the batch system.
        /// </param>
        /// <param name="notificationTime">
        /// The time when the batch has been deleted.
        /// </param>
        public Request(
            Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.DeleteBatchArgs deleteBatchArgs,
            DateTimeOffset notificationTime)
        {
            ArgumentNullException.ThrowIfNull(deleteBatchArgs);

            DeleteBatchArgs = deleteBatchArgs;
            NotificationTime = notificationTime;
        }

        /// <summary>
        /// Data of the deleted batch retrieved from the batch system.
        /// </summary>
        public DeleteBatchArgs DeleteBatchArgs { get; }

        /// <summary>
        /// The time when the batch has been deleted.
        /// </summary>
        public DateTimeOffset NotificationTime { get; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? PCellName { get; init; }
    }
}
