using Opcenter.Sdk.Librarys.UDM_OP.Entities;

namespace Opcenter.Sdk.Librarys.PICore_OP.Facets;

/// <summary>
/// The WorkOrderOperationExtended facet published by PICore_OP for WorkOrderOperation.
/// </summary>
public interface IWorkOrderOperationExtended : IWorkOrderOperationFacet
{
    /// <summary>
    /// The actual start time of the Work Order Operation.
    /// </summary>
    DateTimeOffset? ActualStartTime { get; }

    /// <summary>
    /// The actual end time of the Work Order Operation.
    /// </summary>
    DateTimeOffset? ActualEndTime { get; }

    /// <summary>
    /// TRUE if you want the Work Order Operation to take part in an automatic mechanism for status
    /// propagation in the context of the Work Order. FALSE otherwise. Default: false
    /// </summary>
    bool? IsInExecutionPropagation { get; }

    /// <summary>
    /// The natural identifier of the Equipment where the Work Order Operation will be executed. Maximum
    /// length: 255
    /// </summary>
    string? ActualEquipmentNId { get; }

    /// <summary>
    /// The planned start time of the Work Order Operation.
    /// </summary>
    DateTimeOffset? PlannedStartTime { get; }

    /// <summary>
    /// The planned end time of the Work Order Operation.
    /// </summary>
    DateTimeOffset? PlannedEndTime { get; }

    /// <summary>
    /// TRUE to indicate that the Work Order Operation can be planned by an APS. FALSE otherwise. Default:
    /// false
    /// </summary>
    bool? IsPlannable { get; }

    /// <summary>
    /// The estimated duration (in minutes) of the Work Order Operation.
    /// </summary>
    int? EstimatedDuration { get; }

    /// <summary>
    /// The natural key identifier of the Work Master Operation starting from which the Work Order Operation
    /// has been instantiated. This property must be set in case the Work Master Operation has been created
    /// from scratch and not taken from the Operation catalog. Maximum length: 255
    /// </summary>
    string? WorkMasterOperationNId { get; }

    /// <summary>
    /// The identifier of Work Master whose operation has to be used as template for the Work Order
    /// Operation Maximum length: 255
    /// </summary>
    string? SourceWorkMasterNId { get; }

    /// <summary>
    /// The revision of Work Master whose operation has to be used as template for the Work Order Operation
    /// Maximum length: 255
    /// </summary>
    string? SourceWorkMasterRevision { get; }
}

/// <summary>
/// The PICore_OP extension of WorkOrderOperation.
/// </summary>
public sealed class WorkOrderOperationExtended : WorkOrderOperationFacet, IWorkOrderOperationExtended
{
    /// <inheritdoc />
    public DateTimeOffset? ActualStartTime { get; set; }

    /// <inheritdoc />
    public DateTimeOffset? ActualEndTime { get; set; }

    /// <inheritdoc />
    public bool? IsInExecutionPropagation { get; set; }

    /// <inheritdoc />
    public string? ActualEquipmentNId { get; set; }

    /// <inheritdoc />
    public DateTimeOffset? PlannedStartTime { get; set; }

    /// <inheritdoc />
    public DateTimeOffset? PlannedEndTime { get; set; }

    /// <inheritdoc />
    public bool? IsPlannable { get; set; }

    /// <inheritdoc />
    public int? EstimatedDuration { get; set; }

    /// <inheritdoc />
    public string? WorkMasterOperationNId { get; set; }

    /// <inheritdoc />
    public string? SourceWorkMasterNId { get; set; }

    /// <inheritdoc />
    public string? SourceWorkMasterRevision { get; set; }
}
