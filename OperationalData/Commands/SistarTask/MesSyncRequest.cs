namespace Opcenter.Sdk.OperationalData.Commands.SistarTask;

/// <summary>
/// This command is automatically called when a Batch requests for an Mes Aynchronization from the automation
/// system. The command does not perform any business logic: it is meant to be implemented through the usage
/// of post actions, or attaching an handler to the OnMesSync event, which is fired by the command on commit.
/// </summary>
[OpcenterApp(OpcenterApps.SistarTask)]
public sealed class MesSyncRequest
    : AppCommandBase<MesSyncRequest, MesSyncRequest.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public MesSyncRequest(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for MesSyncRequest.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="onMesSyncEventArgs">
        /// The details of the Batch which has raised the Mes Sync Request from the automation system.
        /// </param>
        public Request(
            Opcenter.Sdk.OperationalData.Entitys.Types.SistarDriver.Contracts.OnMesSyncEventArgs onMesSyncEventArgs)
        {
            ArgumentNullException.ThrowIfNull(onMesSyncEventArgs);

            OnMesSyncEventArgs = onMesSyncEventArgs;
        }

        /// <summary>
        /// The details of the Batch which has raised the Mes Sync Request from the automation system.
        /// </summary>
        public global::Opcenter.Sdk.OperationalData.Entitys.Types.SistarDriver.Contracts.OnMesSyncEventArgs OnMesSyncEventArgs { get; }
    }
}
