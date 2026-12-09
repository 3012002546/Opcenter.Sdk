namespace Opcenter.Sdk.OperationalData.Commands.SistarTask;

/// <summary>
/// Checks if there is already a pending request for the associated MES entity, set as input of the command.
/// If one is found, error -13107 is returned.
/// </summary>
[OpcenterApp(OpcenterApps.SistarTask)]
public sealed class CheckAutomationMessageOnRequest
    : AppCommandBase<CheckAutomationMessageOnRequest, CheckAutomationMessageOnRequest.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CheckAutomationMessageOnRequest(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CheckAutomationMessageOnRequest.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="automationIdentifier">
        /// The identifier of the registration destination of the request. Maximum length: 516
        /// </param>
        /// <param name="messageRequestId">
        /// The unique identifier of the request. Maximum length: 516
        /// </param>
        public Request(string automationIdentifier, string messageRequestId)
        {
            ArgumentNullException.ThrowIfNull(automationIdentifier);
            ArgumentNullException.ThrowIfNull(messageRequestId);

            AutomationIdentifier = automationIdentifier;
            MessageRequestId = messageRequestId;
        }

        /// <summary>
        /// The identifier of the registration destination of the request. Maximum length: 516
        /// </summary>
        public string AutomationIdentifier { get; }

        /// <summary>
        /// The unique identifier of the request. Maximum length: 516
        /// </summary>
        public string MessageRequestId { get; }

        /// <summary>
        /// The correlation identifier between the entity in MES and the corresponding Batch in
        /// BRAUMAT/SISTAR. Maximum length: Max
        /// </summary>
        public string? CorrelationId { get; init; }

        /// <summary>
        /// The action of the request. Maximum length: Max
        /// </summary>
        public string? MessageAction { get; init; }

        /// <summary>
        /// Optionally, the User who initiated the request. Maximum length: Max
        /// </summary>
        public string? User { get; init; }
    }
}
