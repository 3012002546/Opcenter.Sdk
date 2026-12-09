namespace Opcenter.Sdk.OperationalData.Commands.PIInteroperability;

/// <summary>
/// Set SentSource and/or SentDestination properties of InteroperabilityData to false on rows selected by
/// Message Id.
/// </summary>
[OpcenterApp(OpcenterApps.PIInteroperability)]
public sealed class ResetSentPropertiesByMessageId
    : AppCommandBase<ResetSentPropertiesByMessageId, ResetSentPropertiesByMessageId.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ResetSentPropertiesByMessageId(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ResetSentPropertiesByMessageId.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="messageId">
        /// The message id used to retrive the rows that needs to be resent to CN MOM. Maximum length: 255
        /// </param>
        public Request(string messageId)
        {
            ArgumentNullException.ThrowIfNull(messageId);

            MessageId = messageId;
        }

        /// <summary>
        /// The message id used to retrive the rows that needs to be resent to CN MOM. Maximum length: 255
        /// </summary>
        public string MessageId { get; }
    }
}
