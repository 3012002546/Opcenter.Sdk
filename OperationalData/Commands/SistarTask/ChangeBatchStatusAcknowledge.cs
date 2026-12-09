namespace Opcenter.Sdk.OperationalData.Commands.SistarTask;

/// <summary>
/// This command is automatically called when an Acknowledge is propagated by the automation system. The
/// command does not perform any business logic: it is meant to be implemented through the usage of post
/// actions, or attaching an handler to the OnChangeBatchStatusAcknowledge event, which is fired by the
/// command on commit.
/// </summary>
[OpcenterApp(OpcenterApps.SistarTask)]
public sealed class ChangeBatchStatusAcknowledge
    : AppCommandBase<ChangeBatchStatusAcknowledge, ChangeBatchStatusAcknowledge.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ChangeBatchStatusAcknowledge(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ChangeBatchStatusAcknowledge.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="acknowledgeEventArgs">
        /// The details about the Acknowledge.
        /// </param>
        public Request(
            Opcenter.Sdk.OperationalData.Entitys.Types.SistarDriver.Contracts.AcknowledgeEventArgs acknowledgeEventArgs)
        {
            ArgumentNullException.ThrowIfNull(acknowledgeEventArgs);

            AcknowledgeEventArgs = acknowledgeEventArgs;
        }

        /// <summary>
        /// The details about the Acknowledge.
        /// </summary>
        public global::Opcenter.Sdk.OperationalData.Entitys.Types.SistarDriver.Contracts.AcknowledgeEventArgs AcknowledgeEventArgs { get; }

        /// <summary>
        /// The correlation identifier between the MES entity and the Batch in BRAUMAT/SISTAR. Maximum length:
        /// Max
        /// </summary>
        public string? CorrelationId { get; init; }

        /// <summary>
        /// The User who optionally initiated the request. Maximum length: Max
        /// </summary>
        public string? User { get; init; }
    }
}
