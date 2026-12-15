using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.UDM_RF.Reading;

namespace Opcenter.Sdk.Librarys.PICore_MS.Entities;

/// <summary>
/// Represents the set of Materials that are required for the execution of a specific Work Master Operation.
/// The Material Specification can be chosen among all the Materials defined in the system or the Material
/// items of a specific BoM.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class OperationMaterialSpecification : Entity<OperationMaterialSpecification>
{
    private List<OperationMaterialSpecificationFacet>? _facets;

    /// <summary>
    /// The natural identifier of the BOM. Maximum length: 255
    /// </summary>
    public string? BoMNId { get; set; }

    /// <summary>
    /// The revision of the BOM. If the field is empty, the current revision of the BOM is used.
    /// </summary>
    public string? BoMRevision { get; set; }

    /// <summary>
    /// The natural identifier of the BOM item. Maximum length: 255
    /// </summary>
    public string? BoMItemNId { get; set; }

    /// <summary>
    /// The natural identifier of the Material Group. Maximum length: 255
    /// </summary>
    public string? MaterialGroupNId { get; set; }

    /// <summary>
    /// The natural identifier of the Material. Maximum length: 255
    /// </summary>
    public string? MaterialNId { get; set; }

    /// <summary>
    /// The revision of the Material. If the field is empty, the current revision of the Material is used.
    /// </summary>
    public string? MaterialRevision { get; set; }

    /// <summary>
    /// The quantity of required Material, in terms of value and Unit of Measure.
    /// </summary>
    public QuantityType? Quantity { get; set; }

    /// <summary>
    /// The sequence number specifying in which order the material specification will be used.
    /// </summary>
    public int? Sequence { get; set; }

    /// <summary>
    /// Classifies the Material depending on how it is used during the execution of a Work Order Operation,
    /// for example as consumed or produced. No predefined values are provided.
    /// </summary>
    public OperationMaterialSpecificationUsage? Usage { get; set; }

    /// <summary>
    /// Specifies how the Material will be used during the execution of a Work Order Operation. For example,
    /// the Material could represent either the contribution (INPUT) or the result (OUTPUT) of the Work Order
    /// Operation. The pre-defined values that can be assigned to this property are: INPUT and OUTPUT.
    /// </summary>
    public OperationMaterialSpecificationDirection? Direction { get; set; }

    /// <summary>
    /// The association between the Work Master Operation and the Operation Material Specifications.
    /// </summary>
    public WorkMasterOperation? WorkMasterOperation { get; set; }

    /// <summary>
    /// TRUE if the quantity assigned to the material specification can not be scaled. FALSE otherwise.
    /// Default: false
    /// </summary>
    public bool? FixedQuantity { get; set; }

    /// <summary>
    /// This field is used to indicate Materials related to each other. Maximum length: Max
    /// </summary>
    public string? SpecificationTag { get; set; }

    /// <summary>
    /// The natural key identifier of the Operation Material Specification. Maximum length: 255 Part of the
    /// logical key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter InspectionDefinitions field.
    /// </summary>
    public List<OperationMaterialSpecificationInspectionDefinition>? InspectionDefinitions { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Usage.
    /// </summary>
    public Guid? Usage_Id { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Direction.
    /// </summary>
    public Guid? Direction_Id { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by WorkMasterOperation.
    /// </summary>
    public Guid? WorkMasterOperation_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related OperationMaterialSpecificationUsage used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? Usage_IsDeleted { get; set; }

    /// <summary>
    /// The logical deletion value of the related OperationMaterialSpecificationDirection used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? Direction_IsDeleted { get; set; }

    /// <summary>
    /// The logical deletion value of the related WorkMasterOperation used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? WorkMasterOperation_IsDeleted { get; set; }

    /// <summary>
    /// The facets loaded for this OperationMaterialSpecification. Use OfType to select a particular extension.
    /// </summary>
    [JsonIgnore]
    [PublishedIn(OpcenterApps.PICore)]
    public List<OperationMaterialSpecificationFacet>? Facets
    {
        get => _facets;
        set => _facets = Facet<OperationMaterialSpecification>.Attach(this, value);
    }
}
