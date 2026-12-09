namespace Opcenter.Sdk.OperationalData.Commands.Equipment;

/// <summary>
/// Sets the status of the Equipment, without checking the validity of the transition.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class ForceEquipmentStatus
    : AppCommandBase<ForceEquipmentStatus, ForceEquipmentStatus.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ForceEquipmentStatus(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ForceEquipmentStatus.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Equipment.
        /// </param>
        /// <param name="statusNId">
        /// The natural key identifier of the new Status to be assigned to the Equipment. Maximum length: 255
        /// </param>
        public Request(Guid id, string statusNId)
        {
            ArgumentNullException.ThrowIfNull(statusNId);

            Id = id;
            StatusNId = statusNId;
        }

        /// <summary>
        /// The primary key identifier of the Equipment.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The natural key identifier of the new Status to be assigned to the Equipment. Maximum length: 255
        /// </summary>
        public string StatusNId { get; }

        /// <summary>
        /// The primary key identifier of the Equipment State Machine to force status.
        /// </summary>
        public Guid? EquipmentStateMachineId { get; init; }
    }
}
