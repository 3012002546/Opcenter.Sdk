namespace Opcenter.Sdk.OperationalData.Commands.OPCUAHandshakeForPR;

/// <summary>
/// Downloads a Work Order Change Status request to Shop Floor automation, using the provided Verb set as
/// input of the command. The command calls the MESToOPCUAAsyncCall command; in case of failure, the command
/// fires the StatusChangeRequestDownloadErrorRaised event.
/// </summary>
[OpcenterApp(OpcenterApps.OPCUAHandshakeForPR)]
public sealed class MESToOPCUAChangeWorkOrderStatusAsyncCall
    : AppCommandBase<MESToOPCUAChangeWorkOrderStatusAsyncCall, MESToOPCUAChangeWorkOrderStatusAsyncCall.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public MESToOPCUAChangeWorkOrderStatusAsyncCall(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for MESToOPCUAChangeWorkOrderStatusAsyncCall.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="workOrderId">
        /// The Opcenter WorkOrderId input field.
        /// </param>
        /// <param name="verb">
        /// The Opcenter Verb input field. Maximum length: 255.
        /// </param>
        public Request(Guid workOrderId, string verb)
        {
            ArgumentNullException.ThrowIfNull(verb);

            WorkOrderId = workOrderId;
            Verb = verb;
        }

        /// <summary>
        /// The Opcenter WorkOrderId input field.
        /// </summary>
        public Guid WorkOrderId { get; }

        /// <summary>
        /// The Opcenter Verb input field. Maximum length: 255.
        /// </summary>
        public string Verb { get; }
    }
}
