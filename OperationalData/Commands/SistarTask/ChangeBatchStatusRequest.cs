namespace Opcenter.Sdk.OperationalData.Commands.SistarTask;

/// <summary>
/// Fires the ChangeBatchStatusEvent event, which contains all the details to request the status change of a
/// Batch in BRAUMAT/SISTAR. The command performs the following checks on the provided values for the input
/// parameters:
/// </summary>
[OpcenterApp(OpcenterApps.SistarTask)]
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
        /// The details of the Batch.
        /// </param>
        public Request(
            Opcenter.Sdk.OperationalData.Entitys.Types.SistarDriver.Contracts.ChangeBatchStatusArgs changeBatchStatusArgs)
        {
            ArgumentNullException.ThrowIfNull(changeBatchStatusArgs);

            ChangeBatchStatusArgs = changeBatchStatusArgs;
        }

        /// <summary>
        /// The details of the Batch.
        /// </summary>
        public global::Opcenter.Sdk.OperationalData.Entitys.Types.SistarDriver.Contracts.ChangeBatchStatusArgs ChangeBatchStatusArgs { get; }

        /// <summary>
        /// The unique identifier of the Message which can be optionally used to send the request to change
        /// the status of the Batch. Maximum length: Max
        /// </summary>
        public string? MessageId { get; init; }

        /// <summary>
        /// The value of the Automation Identifier parameter used for the routing of the Change Batch Status
        /// request. Maximum length: Max
        /// </summary>
        public string? AutomationIdentifier { get; init; }

        /// <summary>
        /// A correlation identifier between an object in MES and the batch in BRAUMAT/SISTAR. Maximum length:
        /// Max
        /// </summary>
        public string? CorrelationId { get; init; }

        /// <summary>
        /// The User who optionally initiated the request. Maximum length: Max
        /// </summary>
        public string? User { get; init; }
    }
}
