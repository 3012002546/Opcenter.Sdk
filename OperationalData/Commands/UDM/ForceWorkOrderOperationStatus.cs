namespace Opcenter.Sdk.OperationalData.Commands.UDM;

/// <summary>
/// Sets the status of the Work Order Operation, without checking the validity of the transition.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public sealed class ForceWorkOrderOperationStatus
    : AppCommandBase<ForceWorkOrderOperationStatus, ForceWorkOrderOperationStatus.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ForceWorkOrderOperationStatus(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ForceWorkOrderOperationStatus.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Work Order Operation.
        /// </param>
        /// <param name="statusNId">
        /// The natural key identifier of the new status of the Work Order Operation. Maximum length: 255
        /// </param>
        public Request(Guid id, string statusNId)
        {
            ArgumentNullException.ThrowIfNull(statusNId);

            Id = id;
            StatusNId = statusNId;
        }

        /// <summary>
        /// The primary key identifier of the Work Order Operation.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The natural key identifier of the new status of the Work Order Operation. Maximum length: 255
        /// </summary>
        public string StatusNId { get; }
    }
}
