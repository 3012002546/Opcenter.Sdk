namespace Opcenter.Sdk.OperationalData.Commands.OPCUAHandshakeForPR;

/// <summary>
/// Downloads a Work Order Operation Change Status request to Shop Floor automation, using the provided Verb
/// set as input of the command. The command calls the MESToOPCUAAsyncCall command; in case of failure, the
/// command fires the StatusChangeRequestDownloadErrorRaised event.
/// </summary>
[OpcenterApp(OpcenterApps.OPCUAHandshakeForPR)]
public sealed class MESToOPCUAChangeWorkOrderOperationStatusAsyncCall
    : AppCommandBase<MESToOPCUAChangeWorkOrderOperationStatusAsyncCall, MESToOPCUAChangeWorkOrderOperationStatusAsyncCall.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public MESToOPCUAChangeWorkOrderOperationStatusAsyncCall(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for MESToOPCUAChangeWorkOrderOperationStatusAsyncCall.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="workOrderOperationId">
        /// The Opcenter WorkOrderOperationId input field.
        /// </param>
        /// <param name="verb">
        /// The Opcenter Verb input field. Maximum length: 255.
        /// </param>
        public Request(Guid workOrderOperationId, string verb)
        {
            ArgumentNullException.ThrowIfNull(verb);

            WorkOrderOperationId = workOrderOperationId;
            Verb = verb;
        }

        /// <summary>
        /// The Opcenter WorkOrderOperationId input field.
        /// </summary>
        public Guid WorkOrderOperationId { get; }

        /// <summary>
        /// The Opcenter Verb input field. Maximum length: 255.
        /// </summary>
        public string Verb { get; }
    }
}
