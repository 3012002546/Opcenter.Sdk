using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.PICore_OP.Entities;

/// <summary>
/// Represents a set of Actual Material Lots and/or MTUs. You can choose both the Material Lot and the MTU but
/// in the latter case the MTU must belong to the Material Lot. The elements of this set represent the Actual
/// Material when a Work Order Operation is going to be executed.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class ActualMaterialMTU : Entity<ActualMaterialMTU>
{
    private List<ActualMaterialMTUFacet>? _facets;

    /// <summary>
    /// The MTU or Lot that is associated to the Actual Material.
    /// </summary>
    public WorkOrderOperationActualMaterial? WorkOrderOperationActualMaterial { get; set; }

    /// <summary>
    /// The natural key identifier of the MTU associated to the Work Order Operation Actual Material. Maximum
    /// length: 255
    /// </summary>
    public string? MTUNId { get; set; }

    /// <summary>
    /// The quantity of Material, of either the MTU or the Material Lot, associated to the Work Order Actual
    /// Material in terms of value and UoM.
    /// </summary>
    public global::Opcenter.Sdk.Librarys.UDM_RF.Reading.QuantityType? Quantity { get; set; }

    /// <summary>
    /// The natural key identifier of the Material Lot associated to the Work Order Operation Actual Material.
    /// Maximum length: 255
    /// </summary>
    public string? MaterialLotNId { get; set; }

    /// <summary>
    /// The natural key identifier of the Equipment associated to the Work Order Operation Actual Material.
    /// Maximum length: 255
    /// </summary>
    public string? EquipmentNId { get; set; }

    /// <summary>
    /// Natural Identifier of the Material Tracking Unit Aggregate to which the MTU is associated. Maximum
    /// length: 255
    /// </summary>
    public string? MTUAggregateNId { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by WorkOrderOperationActualMaterial.
    /// </summary>
    public Guid? WorkOrderOperationActualMaterial_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related WorkOrderOperationActualMaterial used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? WorkOrderOperationActualMaterial_IsDeleted { get; set; }

    /// <summary>
    /// The facets loaded for this ActualMaterialMTU. Use OfType to select a particular extension.
    /// </summary>
    [JsonIgnore]
    [PublishedIn(OpcenterApps.MaterialIssuing, OpcenterApps.PICore)]
    public List<ActualMaterialMTUFacet>? Facets
    {
        get => _facets;
        set => _facets = Facet<ActualMaterialMTU>.Attach(this, value);
    }
}
