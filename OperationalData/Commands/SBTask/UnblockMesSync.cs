using Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// Releases a batch that is blocked on a MESSyncRequest.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class UnblockMesSync
    : AppCommandBase<UnblockMesSync, UnblockMesSync.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UnblockMesSync(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UnblockMesSync.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="unblockMesSyncArgs">
        /// The data required by the control system in order to unblock the batch.
        /// </param>
        /// <param name="pCellName">
        /// The name of the process cell where the command must be executed. Maximum length: 255
        /// </param>
        public Request(
            Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.UnblockMesSyncArgs unblockMesSyncArgs,
            string pCellName)
        {
            ArgumentNullException.ThrowIfNull(unblockMesSyncArgs);
            ArgumentNullException.ThrowIfNull(pCellName);

            this.unblockMesSyncArgs = unblockMesSyncArgs;
            PCellName = pCellName;
        }

        /// <summary>
        /// The data required by the control system in order to unblock the batch.
        /// </summary>
        public UnblockMesSyncArgs unblockMesSyncArgs { get; }

        /// <summary>
        /// The name of the process cell where the command must be executed. Maximum length: 255
        /// </summary>
        public string PCellName { get; }

        /// <summary>
        /// The unique identifier of the message used to request the execution of an action to the control
        /// system. Maximum length: 255
        /// </summary>
        public string? MessageId { get; init; }
    }
}
