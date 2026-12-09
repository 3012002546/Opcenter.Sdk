namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Sets a new State Machine to a Material Lot.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class SetMaterialLotStateMachine
    : AppCommandBase<SetMaterialLotStateMachine, SetMaterialLotStateMachine.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetMaterialLotStateMachine(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetMaterialLotStateMachine.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Material Lot.
        /// </param>
        /// <param name="stateMachineNId">
        /// The natural key identifier of the State Machine used in the Material Lot. Maximum length: 255
        /// </param>
        public Request(Guid id, string stateMachineNId)
        {
            ArgumentNullException.ThrowIfNull(stateMachineNId);

            Id = id;
            StateMachineNId = stateMachineNId;
        }

        /// <summary>
        /// The primary key identifier of the Material Lot.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The natural key identifier of the State Machine used in the Material Lot. Maximum length: 255
        /// </summary>
        public string StateMachineNId { get; }

        /// <summary>
        /// The natural key identifier of the Status related to the Material Lot. Maximum length: 255
        /// </summary>
        public string? StatusNId { get; init; }
    }
}
