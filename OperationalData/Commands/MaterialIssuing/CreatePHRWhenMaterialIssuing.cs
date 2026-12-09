using Opcenter.Sdk.OperationalData.Entitys.Types.Foundation;
using Opcenter.Sdk.OperationalData.Entitys.Types.ProductionHistory_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.MaterialIssuing;

/// <summary>
/// Creates a Production History Record when issuing a Material either for preparation or consumption. If the
/// system encounters any inconsistency during Material issuing, a Warning type of Record is generated, else
/// an Informational Record is generated.
/// </summary>
[OpcenterApp(OpcenterApps.MaterialIssuing)]
public sealed class CreatePHRWhenMaterialIssuing
    : AppCommandBase<CreatePHRWhenMaterialIssuing, CreatePHRWhenMaterialIssuing.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreatePHRWhenMaterialIssuing(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreatePHRWhenMaterialIssuing.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="messageId">
        /// -
        /// </param>
        /// <param name="sourceId">
        /// -
        /// </param>
        /// <param name="sourceNId">
        /// - Maximum length: 512
        /// </param>
        public Request(int messageId, Guid sourceId, string sourceNId)
        {
            ArgumentNullException.ThrowIfNull(sourceNId);

            MessageId = messageId;
            SourceId = sourceId;
            SourceNId = sourceNId;
        }

        /// <summary>
        /// -
        /// </summary>
        public int MessageId { get; }

        /// <summary>
        /// -
        /// </summary>
        public Guid SourceId { get; }

        /// <summary>
        /// - Maximum length: 512
        /// </summary>
        public string SourceNId { get; }

        /// <summary>
        /// -
        /// </summary>
        public Guid? TaskId { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public List<ApplicationLogParameter>? ApplicationLogParam { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public List<PHRRecordType>? ContextFields { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public bool? IsErrorOrWarning { get; init; }
    }
}
