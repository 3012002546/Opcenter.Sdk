namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// Manages the Acknowledge events (that contained an error code not equal to 0) coming from SIMATIC IT BIL.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class ErrorManagementSafe
    : AppCommandBase<ErrorManagementSafe, ErrorManagementSafe.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ErrorManagementSafe(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ErrorManagementSafe.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="entityName">
        /// The name of the entity. Maximum length: 255
        /// </param>
        /// <param name="xMLMessage">
        /// The XMLMessage content the full notification message in XML format Maximum length: Max
        /// </param>
        /// <param name="acknowledgeEventArgs">
        /// Manages the OnAcknowledge events coming from SIMATIC IT BIL.
        /// </param>
        /// <param name="errorDescription">
        /// Acknowledge error description Maximum length: Max
        /// </param>
        public Request(
            string entityName,
            string xMLMessage,
            Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.AcknowledgeEventArgs acknowledgeEventArgs,
            string errorDescription)
        {
            ArgumentNullException.ThrowIfNull(entityName);
            ArgumentNullException.ThrowIfNull(xMLMessage);
            ArgumentNullException.ThrowIfNull(acknowledgeEventArgs);
            ArgumentNullException.ThrowIfNull(errorDescription);

            EntityName = entityName;
            XMLMessage = xMLMessage;
            AcknowledgeEventArgs = acknowledgeEventArgs;
            ErrorDescription = errorDescription;
        }

        /// <summary>
        /// The name of the entity. Maximum length: 255
        /// </summary>
        public string EntityName { get; }

        /// <summary>
        /// The XMLMessage content the full notification message in XML format Maximum length: Max
        /// </summary>
        public string XMLMessage { get; }

        /// <summary>
        /// Manages the OnAcknowledge events coming from SIMATIC IT BIL.
        /// </summary>
        public global::Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.AcknowledgeEventArgs AcknowledgeEventArgs { get; }

        /// <summary>
        /// The Handle of the Batch Maximum length: 255
        /// </summary>
        public string? BatchHandle { get; init; }

        /// <summary>
        /// Acknowledge error description Maximum length: Max
        /// </summary>
        public string ErrorDescription { get; }
    }
}
