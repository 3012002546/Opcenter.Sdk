using Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;
using Opcenter.Sdk.OperationalData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// Searches for a Process Definition that can manage the SIMATIC BATCH Notification identified by the
/// MessageHeaderFields and MessageBodyFields, which denormalize the Notification Header and Body relevant
/// fields, respectively. The command:
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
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
        /// The Key-value pair list which denormalizes the content of the Notification Message Header.
        /// </param>
        /// <param name="messageBodyFields">
        /// The key-value pair list which denormalizes the content of the Notification Message Body.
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
        /// The Key-value pair list which denormalizes the content of the Notification Message Header.
        /// </summary>
        public List<UserFieldValueParameterType> MessageHeaderFields { get; }

        /// <summary>
        /// The key-value pair list which denormalizes the content of the Notification Message Body.
        /// </summary>
        public List<UserFieldValueParameterType> MessageBodyFields { get; }

        /// <summary>
        /// The list of Notification Message Parameters.
        /// </summary>
        public List<ParameterGet>? MessageParameters { get; init; }

        /// <summary>
        /// The natural key identifier of the Work Order used to optionally link the Work Process to. Maximum
        /// length: 255
        /// </summary>
        public string? WorkOrderNId { get; init; }

        /// <summary>
        /// The natural identifier of the Work Order Operation to optionally link the Work Process to. Maximum
        /// length: 255
        /// </summary>
        public string? WorkOrderOperationNId { get; init; }

        /// <summary>
        /// The natural key identifier assigned to the Work Process. Leave this field empty to let the system
        /// generate it automatically. Maximum length: 255
        /// </summary>
        public string? WorkProcessNId { get; init; }
    }

    /// <summary>
    /// The result returned by CreateAndStartWorkProcessOnNotification.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of unique key identifier of the Work Processes.
        /// </summary>
        public List<Guid>? WorkProcessIds { get; init; }
    }
}
