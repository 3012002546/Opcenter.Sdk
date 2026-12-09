namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Updates a Work Order Operation Equipment Requirement. Assigns the value of Sequence, RequirementTag and
/// PlannedEquipmentNId Properties from the given command inputs: if an empty value is given, it deletes an
/// existing value. This is not applied for the value of the arguments EquipmentGroupNId and EquipmentNId: an
/// empty value does not delete an existing value. Optionally flags the Equipment Requirement setting is as
/// Main. This applies only to Equipment Requirement that specifies the EquipmentGroupNId. Any other Equipment
/// Requirement previously set as Main will have the flag reset. Warning: if you define both the EquipmentNId
/// and EquipmentGroupNId arguments: the command verifies if the piece of Equipment defined by the
/// EquipmentNId is part of Equipment Group defined by the EquipmentGroupNId. If it is not the case, it throws
/// the error 10861. Checks if the given Equipment Requirement Id exists. Throws the error 10300 otherwise.
/// Checks if the PlannedEquipmentNId, EquipmentNId, or EquipmentGroupNId exist. Throws the error 10996
/// otherwise. Checks if the value of the PlannedSetupStartTime is inferior to the value of the
/// PlannedSetupEndTime. Throws the error 11315 otherwise. If the "IsMain" property is set equal to True,
/// checks if the Equipment Group identifier is specified, If not error -10899 is returned;
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class UpdateWorkOrderOperationEquipmentRequirement
    : AppCommandBase<UpdateWorkOrderOperationEquipmentRequirement, UpdateWorkOrderOperationEquipmentRequirement.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateWorkOrderOperationEquipmentRequirement(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateWorkOrderOperationEquipmentRequirement.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Work Order Operation Equipment Requirement that must be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Work Order Operation Equipment Requirement that must be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The new value to be assigned.
        /// </summary>
        public int? Sequence { get; init; }

        /// <summary>
        /// This field is used to define a Requirement Tag. A Requirement Tag helps indicating which
        /// Requirements are related to each other. Maximum length: Max
        /// </summary>
        public string? RequirementTag { get; init; }

        /// <summary>
        /// The natural identifier of the piece of equipment planned by the APS. Maximum length: 255
        /// </summary>
        public string? PlannedEquipmentNId { get; init; }

        /// <summary>
        /// The natural identifier of the Group of Equipment where the Work Order Operation can be executed.
        /// Maximum length: 255
        /// </summary>
        public string? EquipmentGroupNId { get; init; }

        /// <summary>
        /// The natural identifier of the piece of equipment where the Work Order Operation can be executed.
        /// Maximum length: 255
        /// </summary>
        public string? EquipmentNId { get; init; }

        /// <summary>
        /// The planned start time of the setup phase.
        /// </summary>
        public DateTimeOffset? PlannedSetupStartTime { get; init; }

        /// <summary>
        /// The planned end time of the setup phase.
        /// </summary>
        public DateTimeOffset? PlannedSetupEndTime { get; init; }

        /// <summary>
        /// TRUE if the Equipment Requirement is the most relevant in the list; FALSE otherwise. This property
        /// applies to Equipment Group only. Only one Equipment Requirement can be set as Main.
        /// </summary>
        public bool? IsMain { get; init; }
    }
}
