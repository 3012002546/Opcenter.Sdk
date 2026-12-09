using Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.MasterData.Entitys.Types.PICore_MS.Contracts;

/// <summary>
/// Work Master data including Parameters and Work Master Operations
/// </summary>
public class WorkMasterParameterType
{
    /// <summary>
    /// The natural identifier of the Work Master. Maximum length: 255
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Work Master. Maximum length: 255.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Work Master. Maximum length: 512.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The revision of the Work Master. Maximum length: 128.
    /// </summary>
    public string Revision { get; set; } = string.Empty;

    /// <summary>
    /// The natural identifier of the Material Group the Material belongs to. Maximum length: 255
    /// </summary>
    public string? MaterialGroupNId { get; set; }

    /// <summary>
    /// The natural identifier of the Material. Maximum length: 255
    /// </summary>
    public string? MaterialNId { get; set; }

    /// <summary>
    /// The revision of the Material. An empty field implies the use of the current revision of the Material.
    /// Maximum length: 128.
    /// </summary>
    public string? MaterialRevision { get; set; }

    /// <summary>
    /// The quantity of Material in terms of value and Unit of Measure.
    /// </summary>
    public QuantityParameterType? Quantity { get; set; }

    /// <summary>
    /// Type of activity. Maximum length: 255
    /// </summary>
    public string? Type { get; set; }

    /// <summary>
    /// If TRUE, the operations, added to the Work Master, by default, are available as Template. This means
    /// that the Work Master Operations, together with their specifications, can be added to another Work
    /// Master or, at runtime, to a Work Order even if it has not been generated starting from the Work Master
    /// you are currently configuring.
    /// </summary>
    public bool? AvailableAsTemplate { get; set; }

    /// <summary>
    /// The list of process parameters associated to the Work Master.
    /// </summary>
    public List<WorkMasterParameterParameterType>? ProcessParameters { get; set; }

    /// <summary>
    /// The list of Work Master Operations.
    /// </summary>
    public List<WorkMasterOperationParameterType>? WorkMasterOperations { get; set; }

    /// <summary>
    /// If true, this flag means that the Work Master must be deleted
    /// </summary>
    public bool? DeletionFlag { get; set; }
}
