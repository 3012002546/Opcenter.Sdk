using Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// Fires the DeleteBatchEvent.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class DeleteBatchRequest
    : AppCommandBase<DeleteBatchRequest, DeleteBatchRequest.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteBatchRequest(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteBatchRequest.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="deleteBatchArgs">
        /// The data required by the control system in order to delete a batch.
        /// </param>
        /// <param name="pCellName">
        /// The name of the process cell the batch, that has to be deleted, belongs to. Maximum length: 255
        /// </param>
        public Request(
            Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.DeleteBatchArgs deleteBatchArgs,
            string pCellName)
        {
            ArgumentNullException.ThrowIfNull(deleteBatchArgs);
            ArgumentNullException.ThrowIfNull(pCellName);

            this.deleteBatchArgs = deleteBatchArgs;
            PCellName = pCellName;
        }

        /// <summary>
        /// The data required by the control system in order to delete a batch.
        /// </summary>
        public DeleteBatchArgs deleteBatchArgs { get; }

        /// <summary>
        /// The name of the process cell the batch, that has to be deleted, belongs to. Maximum length: 255
        /// </summary>
        public string PCellName { get; }

        /// <summary>
        /// The unique identifier of the message used to request the execution of an action to the control
        /// system. Maximum length: 255
        /// </summary>
        public string? MessageId { get; init; }
    }
}
