using Opcenter.Sdk.OperationalData.Entitys.Types.ProductionHistory.Contracts;
using Opcenter.Sdk.OperationalData.Entitys.Types.ProductionHistory_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.ReadingFunctions.ProductionHistory;

/// <summary>
/// Fetches Production History Records based on the context field values.
/// </summary>
[OpcenterApp(OpcenterApps.ProductionHistory)]
public sealed class FetchProductionHistoryRecords
    : ReadingFunctionBase<FetchProductionHistoryRecords, FetchProductionHistoryRecords.Request, FetchProductionHistoryRecords.Response>
{
    private FetchProductionHistoryRecords()
    {
    }

    /// <summary>
    /// Input parameters for FetchProductionHistoryRecords.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// The list of context values in Key Value format.
        /// </summary>
        public List<ContextFieldValueType>? ContextFieldValues { get; init; }

        /// <summary>
        /// An indicator to know where the traces are to be fetched - on the Tab or on the main page. A True
        /// value indicates traces are to be fetched on the Production History tab. A False value indicates
        /// traces are to be fetched on the Production History Records main page.
        /// </summary>
        public bool? IsTabView { get; init; }

        /// <summary>
        /// The GUID of the entity in focus, if the value of IsTabView property is True. Else NULL, if the
        /// value of IsTabView property is False.
        /// </summary>
        public Guid? EntityId { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public bool? IsAndFilter { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? SourceEntityType { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? WorkOrderNId { get; init; }
    }

    /// <summary>
    /// One record returned by FetchProductionHistoryRecords.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// A term that corresponds to the reason for triggering a transaction. The term is defined in the
        /// code for a respective transaction. For example: An action is defined as Create in the code for a
        /// create transaction, of a Sample or a Work Order or any. Maximum length: 255
        /// </summary>
        public string? Action { get; init; }

        /// <summary>
        /// The actual message in default or English language. Maximum length: 255
        /// </summary>
        public string? ArchievedMessage { get; init; }

        /// <summary>
        /// The identifier of the source that generated the message.
        /// </summary>
        public Guid? SourceId { get; init; }

        /// <summary>
        /// The natural identifier of the source that generated the message. Maximum length: 255
        /// </summary>
        public string? SourceNId { get; init; }

        /// <summary>
        /// The type of the source that generated the message. Maximum length: 255
        /// </summary>
        public string? SourceEntityType { get; init; }

        /// <summary>
        /// The system time at which production history record is generated.
        /// </summary>
        public DateTimeOffset? Timestamp { get; init; }

        /// <summary>
        /// The details of the logged in user. Maximum length: 255
        /// </summary>
        public string? User { get; init; }

        /// <summary>
        /// The full name of the logged in user. Maximum length: 255
        /// </summary>
        public string? UserFullName { get; init; }

        /// <summary>
        /// The identifier of ProductionHistoryRecord entity.
        /// </summary>
        public Guid? Id { get; init; }

        /// <summary>
        /// The short message form of the actual message. Maximum length: 255
        /// </summary>
        public string? ShortMessage { get; init; }

        /// <summary>
        /// The equipment associated with the entity in focus. Maximum length: 255
        /// </summary>
        public string? Location { get; init; }

        /// <summary>
        /// The list of parameters in Key Value format. This property holds the contextual parameter details.
        /// </summary>
        public List<PHRRecordType>? Parameters { get; init; }

        /// <summary>
        /// The parameters of Application Log (in Key Value form) stored in JSON format. Maximum length: Max
        /// </summary>
        public string? JsonParameters { get; init; }

        /// <summary>
        /// The type of production history record such as Informational, Error or Warning. Maximum length: 255
        /// </summary>
        public string Level { get; init; } = string.Empty;

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? LevelStatus { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public List<LogParameterType>? LogParameters { get; init; }
    }
}
