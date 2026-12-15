using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.UDM_OP.Entities;

/// <summary>
/// Describes a Work Order Operation Material Requirement.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public class WorkOrderOperationMaterialRequirement : Entity<WorkOrderOperationMaterialRequirement>
{
    private List<WorkOrderOperationMaterialRequirementFacet>? _facets;

    /// <summary>
    /// The natural key identifier of the Material Group related to the Work Order Operation Material
    /// Requirement. Maximum length: 255
    /// </summary>
    public string? MaterialGroupNId { get; set; }

    /// <summary>
    /// The natural key identifier of the Material related to the Work Order Operation Material Requirement.
    /// Maximum length: 255
    /// </summary>
    public string? MaterialNId { get; set; }

    /// <summary>
    /// The revision of the Work Order Operation Material Requirement.
    /// </summary>
    public string? MaterialRevision { get; set; }

    /// <summary>
    /// The quantity of the Work Order Operation Material Requirement.
    /// </summary>
    public global::Opcenter.Sdk.Librarys.UDM_RF.Reading.QuantityType? Quantity { get; set; }

    /// <summary>
    /// The sequence number of the Work Order Operation Material Requirement.
    /// </summary>
    public int? Sequence { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public WorkOrderOperation? WorkOrderOperation { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by WorkOrderOperation.
    /// </summary>
    public Guid? WorkOrderOperation_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related WorkOrderOperation used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? WorkOrderOperation_IsDeleted { get; set; }

    /// <summary>
    /// The facets loaded for this WorkOrderOperationMaterialRequirement. Use OfType to select a particular extension.
    /// </summary>
    [JsonIgnore]
    [PublishedIn(OpcenterApps.MaterialIssuing, OpcenterApps.PICore, OpcenterApps.SBTask, OpcenterApps.UDM)]
    public List<WorkOrderOperationMaterialRequirementFacet>? Facets
    {
        get => _facets;
        set => _facets = Facet<WorkOrderOperationMaterialRequirement>.Attach(this, value);
    }
}
