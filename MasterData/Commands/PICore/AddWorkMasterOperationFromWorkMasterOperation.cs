namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Adds a Work Master Operation to a Work Master by copying a Work Master Operation from another Work Master.
/// The new Work Master Operation is created with all requested Specifications of the Work Master Operation of
/// origin: Parameter Specifications, Material Specifications, and Equipment Specifications.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class AddWorkMasterOperationFromWorkMasterOperation
    : AppCommandBase<AddWorkMasterOperationFromWorkMasterOperation, AddWorkMasterOperationFromWorkMasterOperation.Request, AddWorkMasterOperationFromWorkMasterOperation.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AddWorkMasterOperationFromWorkMasterOperation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AddWorkMasterOperationFromWorkMasterOperation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="workMasterOperationSourceId">
        /// The primary key identifier of the Work Master Operation to be copied.
        /// </param>
        /// <param name="workMasterDestinationId">
        /// The primary key identifier of the Work Master to which the Work Master Operation will be added.
        /// </param>
        /// <param name="sequence">
        /// A number that specifies a hypothetical execution order of the Work Order Operations (created at
        /// runtime from the Work Master Operations of the Work Master to which you are adding the Work Master
        /// Operation).
        /// </param>
        /// <param name="areMaterialSpecificationsIncluded">
        /// Set to true if you want to include the Material Specifications of the Work Master Operation of
        /// origin. Set to false otherwise.
        /// </param>
        /// <param name="areEquipmentSpecificationsIncluded">
        /// Set to true if you want to include the Equipment Specifications of the Work Master Operation of
        /// origin. Set to false otherwise.
        /// </param>
        /// <param name="areParameterSpecificationsIncluded">
        /// Set to true if you want to include the Parameter Specifications of the Work Master Operation of
        /// origin. Set to false otherwise.
        /// </param>
        public Request(
            Guid workMasterOperationSourceId,
            Guid workMasterDestinationId,
            int sequence,
            bool areMaterialSpecificationsIncluded,
            bool areEquipmentSpecificationsIncluded,
            bool areParameterSpecificationsIncluded)
        {
            WorkMasterOperationSourceId = workMasterOperationSourceId;
            WorkMasterDestinationId = workMasterDestinationId;
            Sequence = sequence;
            AreMaterialSpecificationsIncluded = areMaterialSpecificationsIncluded;
            AreEquipmentSpecificationsIncluded = areEquipmentSpecificationsIncluded;
            AreParameterSpecificationsIncluded = areParameterSpecificationsIncluded;
        }

        /// <summary>
        /// The primary key identifier of the Work Master Operation to be copied.
        /// </summary>
        public Guid WorkMasterOperationSourceId { get; }

        /// <summary>
        /// The primary key identifier of the Work Master to which the Work Master Operation will be added.
        /// </summary>
        public Guid WorkMasterDestinationId { get; }

        /// <summary>
        /// Additional information on the Work Master Operation. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// A number that specifies a hypothetical execution order of the Work Order Operations (created at
        /// runtime from the Work Master Operations of the Work Master to which you are adding the Work Master
        /// Operation).
        /// </summary>
        public int Sequence { get; }

        /// <summary>
        /// The estimation in minutes of the duration of the resulting Work Order Operation.
        /// </summary>
        public int? EstimatedDuration { get; init; }

        /// <summary>
        /// Set to true to be able to add the Work Order Operation, that you are adding, to a Work Order from
        /// the Work Master Operation that you are adding.
        /// </summary>
        public bool? AvailableAtRuntime { get; init; }

        /// <summary>
        /// Set to TRUE if you want that the Status of the Work Order Operations with first Sequence are
        /// automatically updated at runtime, according to the Status change of the respective Work Order, for
        /// the Statuses IsInProgress and IsCompleted. If there are more than one Work Order Operations and if
        /// they are configured with Execution Propagation set to True, each following Work Order Operations
        /// will automatically switch to the Status IsInProgress when the previous Work Order Operation
        /// switches to the Status IsCompleted. The order of the Work Order Operations depend on the Sequence.
        /// Set to FALSE otherwise.
        /// </summary>
        public bool? IsInExecutionPropagation { get; init; }

        /// <summary>
        /// Set to TRUE to indicate that the Work Master Operation, that you are adding, can be planned by an
        /// advanced planning system.
        /// </summary>
        public bool? IsPlannable { get; init; }

        /// <summary>
        /// The name assigned to the Work Master Operation. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Set to true if you want to include the Material Specifications of the Work Master Operation of
        /// origin. Set to false otherwise.
        /// </summary>
        public bool AreMaterialSpecificationsIncluded { get; }

        /// <summary>
        /// Set to true if you want to include the Equipment Specifications of the Work Master Operation of
        /// origin. Set to false otherwise.
        /// </summary>
        public bool AreEquipmentSpecificationsIncluded { get; }

        /// <summary>
        /// Set to true if you want to include the Parameter Specifications of the Work Master Operation of
        /// origin. Set to false otherwise.
        /// </summary>
        public bool AreParameterSpecificationsIncluded { get; }
    }

    /// <summary>
    /// The result returned by AddWorkMasterOperationFromWorkMasterOperation.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the created Work Master Operation.
        /// </summary>
        public Guid? WorkMasterOperationId { get; init; }
    }
}
