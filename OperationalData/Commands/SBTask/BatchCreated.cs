using Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// Aligns the SB task with the batch created on the control system.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class BatchCreated
    : AppCommandBase<BatchCreated, BatchCreated.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public BatchCreated(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for BatchCreated.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="batchDetails">
        /// Batch data retrieved from the batch system.
        /// </param>
        /// <param name="pCellName">
        /// The name of the Process Cell the batch is assigned to. Maximum length: 255
        /// </param>
        public Request(
            Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.BatchDetailProperties batchDetails,
            string pCellName)
        {
            ArgumentNullException.ThrowIfNull(batchDetails);
            ArgumentNullException.ThrowIfNull(pCellName);

            BatchDetails = batchDetails;
            PCellName = pCellName;
        }

        /// <summary>
        /// Batch data retrieved from the batch system.
        /// </summary>
        public BatchDetailProperties BatchDetails { get; }

        /// <summary>
        /// The time when the batch has been created.
        /// </summary>
        public DateTimeOffset? NotificationTime { get; init; }

        /// <summary>
        /// The name of the Process Cell the batch is assigned to. Maximum length: 255
        /// </summary>
        public string PCellName { get; }
    }
}
