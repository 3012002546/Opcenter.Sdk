namespace Opcenter.Sdk.OperationalData.Commands.Equipment;

/// <summary>
/// Sets the status of the Equipment, checking the validity of the transition.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class SetEquipmentStatus
    : AppCommandBase<SetEquipmentStatus, SetEquipmentStatus.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetEquipmentStatus(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetEquipmentStatus.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Equipment.
        /// </param>
        /// <param name="verb">
        /// Defines the action to change the Status of the Equipment. Maximum length: 255
        /// </param>
        public Request(Guid id, string verb)
        {
            ArgumentNullException.ThrowIfNull(verb);

            Id = id;
            Verb = verb;
        }

        /// <summary>
        /// The primary key identifier of the Equipment.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// Defines the action to change the Status of the Equipment. Maximum length: 255
        /// </summary>
        public string Verb { get; }

        /// <summary>
        /// The primary key identifier of the Equipment State Machine to change status.
        /// </summary>
        public Guid? EquipmentStateMachineId { get; init; }
    }
}
