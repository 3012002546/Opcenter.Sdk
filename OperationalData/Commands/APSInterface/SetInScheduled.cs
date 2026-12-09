using Opcenter.Sdk.OperationalData.Entitys.Types.APSInterface_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.APSInterface;

/// <summary>
/// This Command is called by the APS system when the scheduling activity is completed. Several Work Order
/// Operations may have been scheduled.
/// </summary>
[OpcenterApp(OpcenterApps.APSInterface)]
public sealed class SetInScheduled
    : AppCommandBase<SetInScheduled, SetInScheduled.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetInScheduled(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetInScheduled.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="aPSOrderOperations">
        /// The list of all the scheduled Work Order Operations.
        /// </param>
        public Request(
            Opcenter.Sdk.OperationalData.Entitys.Types.APSInterface_OP.Contracts.APSOrderOperationsParameterType aPSOrderOperations)
        {
            ArgumentNullException.ThrowIfNull(aPSOrderOperations);

            APSOrderOperations = aPSOrderOperations;
        }

        /// <summary>
        /// The list of all the scheduled Work Order Operations.
        /// </summary>
        public APSOrderOperationsParameterType APSOrderOperations { get; }
    }
}
