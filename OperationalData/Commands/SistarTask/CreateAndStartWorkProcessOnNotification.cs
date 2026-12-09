using Opcenter.Sdk.OperationalData.Entitys.Types.SistarDriver.Contracts;
using Opcenter.Sdk.OperationalData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.SistarTask;

/// <summary>
/// Searches for a suitable Process Definition to manage an MES Sync Request. The command will search for a
/// Process Definition associated with the following Process Context Definitions:
/// </summary>
[OpcenterApp(OpcenterApps.SistarTask)]
public sealed class CreateAndStartWorkProcessOnNotification
    : AppCommandBase<CreateAndStartWorkProcessOnNotification, CreateAndStartWorkProcessOnNotification.Request, CreateAndStartWorkProcessOnNotification.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateAndStartWorkProcessOnNotification(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateAndStartWorkProcessOnNotification.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="messageHeaderFields">
        /// The list of fields propagated within the Header section of an Mes Sync Request Message, in terms
        /// of field name and value.
        /// </param>
        /// <param name="messageBodyFields">
        /// The list of fields propagated within the Body section of an Mes Sync Request Message, in terms of
        /// field name and value.
        /// </param>
        public Request(
            List<Opcenter.Sdk.OperationalData.Entitys.Types.UDM_RF.Contracts.UserFieldValueParameterType> messageHeaderFields,
            List<Opcenter.Sdk.OperationalData.Entitys.Types.UDM_RF.Contracts.UserFieldValueParameterType> messageBodyFields)
        {
            ArgumentNullException.ThrowIfNull(messageHeaderFields);
            ArgumentNullException.ThrowIfNull(messageBodyFields);

            MessageHeaderFields = messageHeaderFields;
            MessageBodyFields = messageBodyFields;
        }

        /// <summary>
        /// The list of fields propagated within the Header section of an Mes Sync Request Message, in terms
        /// of field name and value.
        /// </summary>
        public List<UserFieldValueParameterType> MessageHeaderFields { get; }

        /// <summary>
        /// The list of fields propagated within the Body section of an Mes Sync Request Message, in terms of
        /// field name and value.
        /// </summary>
        public List<UserFieldValueParameterType> MessageBodyFields { get; }

        /// <summary>
        /// The list of Batch Parameters propagated with an Mes Sync Request.
        /// </summary>
        public List<SistarGetParameter>? MessageParameters { get; init; }

        /// <summary>
        /// The natural key identifier of a Work Order to be associated with the newly created Work
        /// Process(es). Maximum length: Max
        /// </summary>
        public string? WorkOrderNId { get; init; }

        /// <summary>
        /// The natural key identifier of a Work Order Operation to be associated with the newly created Work
        /// Process(es). Maximum length: Max
        /// </summary>
        public string? WorkOrderOperationNId { get; init; }

        /// <summary>
        /// In case only one Work Process has to be created, you can specify explcitely its natural key
        /// identifier; otherwise the system will automatically generate it through the default Autonumbering
        /// algorithm. Maximum length: Max
        /// </summary>
        public string? WorkProcessNId { get; init; }
    }

    /// <summary>
    /// The result returned by CreateAndStartWorkProcessOnNotification.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of newly created Work Processes key identifier.
        /// </summary>
        public List<Guid>? WorkProcessIds { get; init; }
    }
}
