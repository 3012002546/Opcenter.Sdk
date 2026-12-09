using Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// Aligns the status of SB task with the status of the batch on the control system.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class BatchStateChanged
    : AppCommandBase<BatchStateChanged, BatchStateChanged.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public BatchStateChanged(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for BatchStateChanged.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="batchDetails">
        /// The data of the batch whose status has been changed in the control system.
        /// </param>
        /// <param name="parameters">
        /// The parameters of the batch whose status has been changed.
        /// </param>
        public Request(
            Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.BatchDetailProperties batchDetails,
            List<Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.ParameterGet> parameters)
        {
            ArgumentNullException.ThrowIfNull(batchDetails);
            ArgumentNullException.ThrowIfNull(parameters);

            BatchDetails = batchDetails;
            Parameters = parameters;
        }

        /// <summary>
        /// The data of the batch whose status has been changed in the control system.
        /// </summary>
        public BatchDetailProperties BatchDetails { get; }

        /// <summary>
        /// The time when the batch status is changed on the control system.
        /// </summary>
        public DateTimeOffset? NotificationTime { get; init; }

        /// <summary>
        /// The parameters of the batch whose status has been changed.
        /// </summary>
        public List<ParameterGet> Parameters { get; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? PCellName { get; init; }
    }
}
