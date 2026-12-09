using Opcenter.Sdk.OperationalData.Entitys.Types.Foundation;
using Opcenter.Sdk.OperationalData.Entitys.Types.ProductionHistory_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.ProductionHistory;

/// <summary>
/// Creates a Production History Record based on the details of the transaction that is triggered. The command
/// takes all the details of the triggered transaction as input. It checks the value set for Configuration
/// Key: EnableEventBasedTracing. If it is set to True, the TraceProductionRecord event is fired. If it is set
/// to False, the AddProductionTraces internal command is called.
/// </summary>
[OpcenterApp(OpcenterApps.ProductionHistory)]
public sealed class CreateProductionRecord
    : AppCommandBase<CreateProductionRecord, CreateProductionRecord.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateProductionRecord(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateProductionRecord.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="sourceType">
        /// The type of the source that generated the message. For example, Material Tracking Unit or Material
        /// Lot or any entity. Maximum length: 512
        /// </param>
        /// <param name="sourceId">
        /// The identifier of the source that generated the message.
        /// </param>
        /// <param name="sourceNId">
        /// The natural identifier of the source that generated the message. Maximum length: 255
        /// </param>
        /// <param name="action">
        /// A term that corresponds to the reason for triggering a transaction. The term is defined in the
        /// code for a respective transaction. For example: An action is defined as Create in the code for a
        /// create transaction, of a Sample or a Work Order or any. Maximum length: 255
        /// </param>
        /// <param name="messageId">
        /// The identifier of the production history record.
        /// </param>
        /// <param name="owner">
        /// Name of Functional Block or App or Extension App that owns the Production History Record. Maximum
        /// length: 510
        /// </param>
        public Request(string sourceType, Guid sourceId, string sourceNId, string action, int messageId, string owner)
        {
            ArgumentNullException.ThrowIfNull(sourceType);
            ArgumentNullException.ThrowIfNull(sourceNId);
            ArgumentNullException.ThrowIfNull(action);
            ArgumentNullException.ThrowIfNull(owner);

            SourceType = sourceType;
            SourceId = sourceId;
            SourceNId = sourceNId;
            Action = action;
            MessageId = messageId;
            Owner = owner;
        }

        /// <summary>
        /// The type of the source that generated the message. For example, Material Tracking Unit or Material
        /// Lot or any entity. Maximum length: 512
        /// </summary>
        public string SourceType { get; }

        /// <summary>
        /// The identifier of the source that generated the message.
        /// </summary>
        public Guid SourceId { get; }

        /// <summary>
        /// The natural identifier of the source that generated the message. Maximum length: 255
        /// </summary>
        public string SourceNId { get; }

        /// <summary>
        /// A term that corresponds to the reason for triggering a transaction. The term is defined in the
        /// code for a respective transaction. For example: An action is defined as Create in the code for a
        /// create transaction, of a Sample or a Work Order or any. Maximum length: 255
        /// </summary>
        public string Action { get; }

        /// <summary>
        /// The command that generated the production history record. Maximum length: 255
        /// </summary>
        public string? CommandName { get; init; }

        /// <summary>
        /// The identifier of the production history record.
        /// </summary>
        public int MessageId { get; }

        /// <summary>
        /// The list of parameters in Key Value format. This property holds the contextual parameter details.
        /// </summary>
        public List<PHRRecordType>? ListContext { get; init; }

        /// <summary>
        /// Name of Functional Block or App or Extension App that owns the Production History Record. Maximum
        /// length: 510
        /// </summary>
        public string Owner { get; }

        /// <summary>
        /// The details of parameters contained in the record, such as its Name, Value and Type.
        /// </summary>
        public List<ApplicationLogParameter>? PHRMessageParams { get; init; }

        /// <summary>
        /// The identifier of the logged in user. Maximum length: 255
        /// </summary>
        public string? UserId { get; init; }

        /// <summary>
        /// The name of the logged in user. Maximum length: 255
        /// </summary>
        public string? UserName { get; init; }

        /// <summary>
        /// The equipment associated with the entity in focus. Maximum length: 255
        /// </summary>
        public string? Location { get; init; }

        /// <summary>
        /// The details of the field contained in the PHRecordUpdateDetailsType Parameter Type.
        /// </summary>
        public List<PHRecordUpdateDetailsType>? PHRUpdates { get; init; }
    }
}
