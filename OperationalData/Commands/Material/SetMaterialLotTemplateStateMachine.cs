namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Sets a new State Machine to a Material Lot Template.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class SetMaterialLotTemplateStateMachine
    : AppCommandBase<SetMaterialLotTemplateStateMachine, SetMaterialLotTemplateStateMachine.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetMaterialLotTemplateStateMachine(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetMaterialLotTemplateStateMachine.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Material Lot Template.
        /// </param>
        /// <param name="stateMachineNId">
        /// The natural key identifier of the State Machine, on which the Initial Status, assigned to the
        /// Material Lot created by the template, is based. Maximum length: 255
        /// </param>
        public Request(Guid id, string stateMachineNId)
        {
            ArgumentNullException.ThrowIfNull(stateMachineNId);

            Id = id;
            StateMachineNId = stateMachineNId;
        }

        /// <summary>
        /// The primary key identifier of the Material Lot Template.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The natural key identifier of the State Machine, on which the Initial Status, assigned to the
        /// Material Lot created by the template, is based. Maximum length: 255
        /// </summary>
        public string StateMachineNId { get; }
    }
}
