namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Updates an existing instance of a Work Master Operation with the specified input. Fields with Null value
/// will not be updated. The command may return the following error codes, if some checks on input parameters
/// fail:
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class UpdateWorkMasterOperation
    : AppCommandBase<UpdateWorkMasterOperation, UpdateWorkMasterOperation.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateWorkMasterOperation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateWorkMasterOperation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Work Master Operation to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Work Master Operation to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The name assigned to the Work Master Operation. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Work Master Operation. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// TRUE if you want the Work Order Operation, which is the runtime instance of the Work Master
        /// Operation, to take part in an automatic mechanism for status propagation in the context of the
        /// Work Order. FALSE otherwise.
        /// </summary>
        public bool? IsInExecutionPropagation { get; init; }

        /// <summary>
        /// Specifies in what order the Work Master or the Operation is assigned to the Work Master.
        /// </summary>
        public int? Sequence { get; init; }

        /// <summary>
        /// TRUE if you want the Operation Specifications, linked to the Work Master, to be available at
        /// runtime in order to be used as Requirements of a Work Order Operation. FALSE otherwise.
        /// </summary>
        public bool? AvailableAtRuntime { get; init; }

        /// <summary>
        /// TRUE if you want the Work Order Operation, which is the runtime instance of the Work Master
        /// Operation, to be planned by an APS in the context of the Work Order. FALSE otherwise.
        /// </summary>
        public bool? IsPlannable { get; init; }

        /// <summary>
        /// The estimated duration (in minutes) of the Work Master Operation.
        /// </summary>
        public int? EstimatedDuration { get; init; }

        /// <summary>
        /// The natural identifier of the piece of Equipment. Maximum length: 255
        /// </summary>
        public string? EquipmentNId { get; init; }

        /// <summary>
        /// The natural identifier of the State Machine. Maximum length: 255
        /// </summary>
        public string? StateMachineNId { get; init; }
    }
}
