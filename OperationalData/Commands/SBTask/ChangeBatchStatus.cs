using Opcenter.Sdk.OperationalData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// On the basis of the SB Task Guid, retrieves the necessary data in order to call the
/// ChangeBatchStatusRequest command.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class ChangeBatchStatus
    : AppCommandBase<ChangeBatchStatus, ChangeBatchStatus.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ChangeBatchStatus(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ChangeBatchStatus.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The identifier of the batch, whose status has to be changed on the control system.
        /// </param>
        /// <param name="statusInfo">
        /// Data required to change the batch status.
        /// </param>
        public Request(Guid id, StatusEventArgs statusInfo)
        {
            ArgumentNullException.ThrowIfNull(statusInfo);

            Id = id;
            this.statusInfo = statusInfo;
        }

        /// <summary>
        /// The identifier of the batch, whose status has to be changed on the control system.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// Data required to change the batch status.
        /// </summary>
        public StatusEventArgs statusInfo { get; }

        /// <summary>
        /// The unique identifier of the message used to request the execution of an action to the control
        /// system. Maximum length: 255
        /// </summary>
        public string? MessageId { get; init; }
    }
}
