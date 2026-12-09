using Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Reading;

namespace Opcenter.Sdk.MasterData.Entitys.PICore_MS;

/// <summary>
/// Represents a Work Master. The Work Master describes a process which can be applied to any manufacturing
/// procedure. It defines the production processes such as the production of a finished product, but also
/// other processes such as material conditioning or production line clean-in-place.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class WorkMaster : Entity<WorkMaster>
{
    /// <summary>
    /// The Opcenter Revision field.
    /// </summary>
    public string? Revision { get; set; }

    /// <summary>
    /// The Opcenter SourceRevision field.
    /// </summary>
    public string? SourceRevision { get; set; }

    /// <summary>
    /// The Opcenter IsCurrent field.
    /// </summary>
    public bool IsCurrent { get; set; }

    /// <summary>
    /// The natural key identifier of the Work Master. Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Work Master.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Work Master.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The natural key identifier of the Material Group the Material belongs to . Maximum length: 255
    /// </summary>
    public string? MaterialGroupNId { get; set; }

    /// <summary>
    /// The natural identifier of the Material produced by the Work Master. Maximum length: 255
    /// </summary>
    public string? MaterialNId { get; set; }

    /// <summary>
    /// The revision of the Material produced by the Work Master. If this field is empty, the current revision
    /// of the Material is used.
    /// </summary>
    public string? MaterialRevision { get; set; }

    /// <summary>
    /// The quantity of Material in terms of value and Unit of Measure.
    /// </summary>
    public QuantityType? Quantity { get; set; }

    /// <summary>
    /// Type of activity. Maximum length: 255
    /// </summary>
    public string? Type { get; set; }

    /// <summary>
    /// TRUE if you want the operations, added to the Work Master, to be, by default, available as Template.
    /// This means that the Work Master Operations, together with their specifications, can be added to
    /// another Work Master or, at runtime, to a Work Order even if it has not been generated starting from
    /// the Work Master you are currently configuring. FALSE otherwise. Default: false
    /// </summary>
    public bool? AvailableAsTemplate { get; set; }

    /// <summary>
    /// The Opcenter WorkMasterOperations field.
    /// </summary>
    public List<WorkMasterOperation>? WorkMasterOperations { get; set; }

    /// <summary>
    /// The Opcenter HeaderParameters field.
    /// </summary>
    public List<WorkMasterHeaderParameter>? HeaderParameters { get; set; }
}
