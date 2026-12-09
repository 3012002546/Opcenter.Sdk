namespace Opcenter.Sdk.OperationalData.Commands.SistarTask;

/// <summary>
/// Checks if there is a message request pending for the notification. In case one is found, it is removed
/// from database.
/// </summary>
[OpcenterApp(OpcenterApps.SistarTask)]
public sealed class CheckAutomationMessageOnNotification
    : AppCommandBase<CheckAutomationMessageOnNotification, CheckAutomationMessageOnNotification.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CheckAutomationMessageOnNotification(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CheckAutomationMessageOnNotification.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="automationIdentifier">
        /// The identifier of the registration destination of the notification. Maximum length: 516
        /// </param>
        public Request(string automationIdentifier)
        {
            ArgumentNullException.ThrowIfNull(automationIdentifier);

            AutomationIdentifier = automationIdentifier;
        }

        /// <summary>
        /// The identifier of the registration destination of the notification. Maximum length: 516
        /// </summary>
        public string AutomationIdentifier { get; }

        /// <summary>
        /// The unique identifier of the request. Maximum length: 516
        /// </summary>
        public string? MessageRequestId { get; init; }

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

        /// <summary>
        /// TRUE to actually remove the record, if one is found on database; FALSE otherwise (the record will
        /// be marked ToBeCleaned instead).
        /// </summary>
        public bool? ToBeDeleted { get; init; }
    }
}
