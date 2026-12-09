using Opcenter.Sdk.OperationalData.Entitys.Types.ProductionHistory_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.ProductionHistory;

/// <summary>
/// Migrates Application Log Messages to Production History Records. During migration, the command deletes or
/// retains the Application Log messages depending on the input property configuration. The command takes the
/// following input:
/// </summary>
[OpcenterApp(OpcenterApps.ProductionHistory)]
public sealed class MigrateApplicationLogMessageToProductionHistoryRecord
    : AppCommandBase<MigrateApplicationLogMessageToProductionHistoryRecord, MigrateApplicationLogMessageToProductionHistoryRecord.Request, MigrateApplicationLogMessageToProductionHistoryRecord.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public MigrateApplicationLogMessageToProductionHistoryRecord(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for MigrateApplicationLogMessageToProductionHistoryRecord.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="deleteMigratedApplicationLogMessages">
        /// The configuration to delete or retain the messages as Application Logs. A True value indicates
        /// deleting of messages as Apllication Logs after migration to Production History. A False value
        /// indicates messages are retained as Application Logs also along with Production History.
        /// </param>
        /// <param name="messageIdOwnerList">
        /// A List of messages to be migrated in the form of a combination of message Id and Owner.
        /// </param>
        public Request(
            bool deleteMigratedApplicationLogMessages,
            List<Opcenter.Sdk.OperationalData.Entitys.Types.ProductionHistory_OP.Contracts.ApplicationLogKeyType> messageIdOwnerList)
        {
            ArgumentNullException.ThrowIfNull(messageIdOwnerList);

            DeleteMigratedApplicationLogMessages = deleteMigratedApplicationLogMessages;
            MessageIdOwnerList = messageIdOwnerList;
        }

        /// <summary>
        /// The configuration to delete or retain the messages as Application Logs. A True value indicates
        /// deleting of messages as Apllication Logs after migration to Production History. A False value
        /// indicates messages are retained as Application Logs also along with Production History.
        /// </summary>
        public bool DeleteMigratedApplicationLogMessages { get; }

        /// <summary>
        /// A List of messages to be migrated in the form of a combination of message Id and Owner.
        /// </summary>
        public List<ApplicationLogKeyType> MessageIdOwnerList { get; }
    }

    /// <summary>
    /// The result returned by MigrateApplicationLogMessageToProductionHistoryRecord.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// A count of messages that are migrated.
        /// </summary>
        public int? MigratedRecordsCount { get; init; }
    }
}
