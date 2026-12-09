using Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// Sets the batch quantity on the control system.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class SetBatchQuantity
    : AppCommandBase<SetBatchQuantity, SetBatchQuantity.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetBatchQuantity(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetBatchQuantity.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="setBatchQuantityArgs">
        /// The data required by the control system in order to set the batch quantity.
        /// </param>
        /// <param name="pCellName">
        /// The name of the process cell where the command must be executed. Maximum length: 255
        /// </param>
        public Request(
            Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.SetBatchQuantityArgs setBatchQuantityArgs,
            string pCellName)
        {
            ArgumentNullException.ThrowIfNull(setBatchQuantityArgs);
            ArgumentNullException.ThrowIfNull(pCellName);

            this.setBatchQuantityArgs = setBatchQuantityArgs;
            PCellName = pCellName;
        }

        /// <summary>
        /// The data required by the control system in order to set the batch quantity.
        /// </summary>
        public SetBatchQuantityArgs setBatchQuantityArgs { get; }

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
