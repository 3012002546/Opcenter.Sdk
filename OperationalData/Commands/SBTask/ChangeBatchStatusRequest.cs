namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// Fires the ChangeBatchStatusEvent.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class ChangeBatchStatusRequest
    : AppCommandBase<ChangeBatchStatusRequest, ChangeBatchStatusRequest.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ChangeBatchStatusRequest(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ChangeBatchStatusRequest.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="changeBatchStatusArgs">
        /// The data required by the control system in order to change the batch status.
        /// </param>
        /// <param name="pCellName">
        /// The name of the process cell the batch belongs to. Maximum length: 255
        /// </param>
        public Request(
            Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.ChangeBatchStatusArgs changeBatchStatusArgs,
            string pCellName)
        {
            ArgumentNullException.ThrowIfNull(changeBatchStatusArgs);
            ArgumentNullException.ThrowIfNull(pCellName);

            this.changeBatchStatusArgs = changeBatchStatusArgs;
            PCellName = pCellName;
        }

        /// <summary>
        /// The data required by the control system in order to change the batch status.
        /// </summary>
        public global::Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.ChangeBatchStatusArgs changeBatchStatusArgs { get; }

        /// <summary>
        /// The name of the process cell the batch belongs to. Maximum length: 255
        /// </summary>
        public string PCellName { get; }

        /// <summary>
        /// The unique identifier of the message used to request the execution of an action to the control
        /// system. Maximum length: 255
        /// </summary>
        public string? MessageId { get; init; }
    }
}
