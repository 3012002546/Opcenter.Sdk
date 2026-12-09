using Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// You can use this command together with OnGeneric event in order to send requests and receive
/// Acknowledges/Reponses/Notifications to/from SIMATIC BATCH each time you don't find a command/event,
/// appropriate for the custom logic you want to execute on SIMATIC BATCH. Fires the GenericCommandEvent.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class GenericCommand
    : AppCommandBase<GenericCommand, GenericCommand.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public GenericCommand(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for GenericCommand.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="genericCommandArgs">
        /// The data required by the control system in order to delete a batch.
        /// </param>
        /// <param name="pCellName">
        /// The name of the process cell the batch, that has to be deleted, belongs to. Maximum length: 255
        /// </param>
        public Request(
            Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.GenericCommandArgs genericCommandArgs,
            string pCellName)
        {
            ArgumentNullException.ThrowIfNull(genericCommandArgs);
            ArgumentNullException.ThrowIfNull(pCellName);

            this.genericCommandArgs = genericCommandArgs;
            PCellName = pCellName;
        }

        /// <summary>
        /// The data required by the control system in order to delete a batch.
        /// </summary>
        public GenericCommandArgs genericCommandArgs { get; }

        /// <summary>
        /// The name of the process cell the batch, that has to be deleted, belongs to. Maximum length: 255
        /// </summary>
        public string PCellName { get; }
    }
}
