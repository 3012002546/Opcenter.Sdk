using Opcenter.Sdk.Librarys.UDM_OP.Entities;
using Opcenter.Sdk.Librarys.UDM_RF.Reading;

namespace Opcenter.Sdk.Librarys.PICore_OP.Facets;

/// <summary>
/// The WorkOrderExtended facet published by PICore_OP for WorkOrder.
/// </summary>
public interface IWorkOrderExtended : IWorkOrderFacet
{
    /// <summary>
    /// The planned start time of the Work Order.
    /// </summary>
    DateTimeOffset? PlannedStartTime { get; }

    /// <summary>
    /// The planned end time of the Work Order.
    /// </summary>
    DateTimeOffset? PlannedEndTime { get; }

    /// <summary>
    /// The actual start time of the Work Order.
    /// </summary>
    DateTimeOffset? ActualStartTime { get; }

    /// <summary>
    /// The actual end time of the Work Order.
    /// </summary>
    DateTimeOffset? ActualEndTime { get; }

    /// <summary>
    /// The actual quantity of the Work Order.
    /// </summary>
    QuantityType? ActualQuantity { get; }

    /// <summary>
    /// For future use. Default: false
    /// </summary>
    bool? IsFavourite { get; }

    /// <summary>
    /// The natural identifier of the Work Order, starting from which the Work Order Extended is created.
    /// Maximum length: 255
    /// </summary>
    string? SourceWorkOrderNId { get; }

    /// <summary>
    /// The natural identifier of the Work Master that is the source of the Work Order. Maximum length: 255
    /// </summary>
    string? WorkMasterNId { get; }

    /// <summary>
    /// The revision of the Work Master that is the source of the Work Order. An empty field implies the use
    /// of the current revision of the work master.
    /// </summary>
    string? WorkMasterRevision { get; }

    /// <summary>
    /// The natural identifier of the Order. Maximum length: 255
    /// </summary>
    string? OrderNId { get; }

    /// <summary>
    /// Type of activity. Maximum length: 255
    /// </summary>
    string? Type { get; }

    /// <summary>
    /// The Priority of the Work Order.
    /// </summary>
    int? Priority { get; }
}

/// <summary>
/// The PICore_OP extension of WorkOrder.
/// </summary>
public sealed class WorkOrderExtended : WorkOrderFacet, IWorkOrderExtended
{
    /// <inheritdoc />
    public DateTimeOffset? PlannedStartTime { get; set; }

    /// <inheritdoc />
    public DateTimeOffset? PlannedEndTime { get; set; }

    /// <inheritdoc />
    public DateTimeOffset? ActualStartTime { get; set; }

    /// <inheritdoc />
    public DateTimeOffset? ActualEndTime { get; set; }

    /// <inheritdoc />
    public QuantityType? ActualQuantity { get; set; }

    /// <inheritdoc />
    public bool? IsFavourite { get; set; }

    /// <inheritdoc />
    public string? SourceWorkOrderNId { get; set; }

    /// <inheritdoc />
    public string? WorkMasterNId { get; set; }

    /// <inheritdoc />
    public string? WorkMasterRevision { get; set; }

    /// <inheritdoc />
    public string? OrderNId { get; set; }

    /// <inheritdoc />
    public string? Type { get; set; }

    /// <inheritdoc />
    public int? Priority { get; set; }
}
