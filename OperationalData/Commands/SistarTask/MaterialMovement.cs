using Opcenter.Sdk.OperationalData.Entitys.Types.SistarDriver.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.SistarTask;

/// <summary>
/// This command is automatically called when a MaterialMovement Notification is received from the automation
/// system. The command does not perform any business logic: it is meant to be implemented through the usage
/// of post actions, or attaching an handler to the OnMaterialMovement event, which is fired by the command on
/// commit.
/// </summary>
[OpcenterApp(OpcenterApps.SistarTask)]
public sealed class MaterialMovement
    : AppCommandBase<MaterialMovement, MaterialMovement.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public MaterialMovement(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for MaterialMovement.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="onMaterialMovementEventArgs">
        /// The details of a Movement operation which has just been notified by the automation system.
        /// </param>
        public Request(
            Opcenter.Sdk.OperationalData.Entitys.Types.SistarDriver.Contracts.OnMaterialMovementEventArgs onMaterialMovementEventArgs)
        {
            ArgumentNullException.ThrowIfNull(onMaterialMovementEventArgs);

            OnMaterialMovementEventArgs = onMaterialMovementEventArgs;
        }

        /// <summary>
        /// The details of a Movement operation which has just been notified by the automation system.
        /// </summary>
        public OnMaterialMovementEventArgs OnMaterialMovementEventArgs { get; }
    }
}
