namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// Manages the OnBatchCreatedAcknowledge events coming from SIMATIC IT BIL.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class CreateBatchAcknowledgeSafe
    : AppCommandBase<CreateBatchAcknowledgeSafe, CreateBatchAcknowledgeSafe.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateBatchAcknowledgeSafe(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateBatchAcknowledgeSafe.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="acknowledgeEventArgs">
        /// The data required by the Control System in order to fill the body of the
        /// CreateBatchAcknowledgeEventArgs event message.
        /// </param>
        /// <param name="xMLMessage">
        /// The XMLMessage content the full notification message in XML format Maximum length: Max
        /// </param>
        /// <param name="batchHandle">
        /// The Handle of the Batch Maximum length: 255
        /// </param>
        public Request(
            Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.AcknowledgeEventArgs acknowledgeEventArgs,
            string xMLMessage,
            string batchHandle)
        {
            ArgumentNullException.ThrowIfNull(acknowledgeEventArgs);
            ArgumentNullException.ThrowIfNull(xMLMessage);
            ArgumentNullException.ThrowIfNull(batchHandle);

            AcknowledgeEventArgs = acknowledgeEventArgs;
            XMLMessage = xMLMessage;
            BatchHandle = batchHandle;
        }

        /// <summary>
        /// The data required by the Control System in order to fill the body of the
        /// CreateBatchAcknowledgeEventArgs event message.
        /// </summary>
        public global::Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.AcknowledgeEventArgs AcknowledgeEventArgs { get; }

        /// <summary>
        /// The XMLMessage content the full notification message in XML format Maximum length: Max
        /// </summary>
        public string XMLMessage { get; }

        /// <summary>
        /// The Handle of the Batch Maximum length: 255
        /// </summary>
        public string BatchHandle { get; }
    }
}
