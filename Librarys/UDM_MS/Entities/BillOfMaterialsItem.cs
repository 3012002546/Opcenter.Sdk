using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.UDM_MS.Reading;
using Opcenter.Sdk.Librarys.UDM_RF.Reading;

namespace Opcenter.Sdk.Librarys.UDM_MS.Entities;

/// <summary>
/// Defines a Bill of Materials Item.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public class BillOfMaterialsItem : Entity<BillOfMaterialsItem>
{
    private List<BillOfMaterialsItemFacet>? _facets;

    /// <summary>
    /// The natural key identifier of the Bill of Materials Item. Maximum length: 255 Part of the logical key
    /// in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Bill of Materials Item.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Bill of Materials Item.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The Alternative Type of the Bill of Materials.
    /// </summary>
    public AlternativeType_Siemens_SimaticIT_MasterData_UDM_MS_MSModel_Types? Alternative { get; set; }

    /// <summary>
    /// The natural key identifier of the Material related to the Bill of Materials Item. Maximum length: 255
    /// </summary>
    public string? MaterialNId { get; set; }

    /// <summary>
    /// The revision of the Material. Maximum length: 255
    /// </summary>
    public string? MaterialRevision { get; set; }

    /// <summary>
    /// The actual quantity of the Bill of Materials Item.
    /// </summary>
    public QuantityType? Quantity { get; set; }

    /// <summary>
    /// The natural key identifier of the Bill of Materials Item Operation. Maximum length: 255
    /// </summary>
    public string? OperationNId { get; set; }

    /// <summary>
    /// The revision of the Bill of Materials Item Operation.
    /// </summary>
    public string? OperationRevision { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public BillOfMaterials? BillOfMaterials { get; set; }

    /// <summary>
    /// The natural key identifier of the Material Group NId related to the Bill of Materials Item. Maximum
    /// length: 255
    /// </summary>
    public string? MaterialGroupNId { get; set; }

    /// <summary>
    /// The sequence number of the Bill of Materials Item.
    /// </summary>
    public int? Sequence { get; set; }

    /// <summary>
    /// Indicates if the Material specified can be used as it is.
    /// </summary>
    public global::Opcenter.Sdk.Librarys.UDM_RF.Reading.LinkType? UseBillOfMaterials { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by BillOfMaterials.
    /// </summary>
    public Guid? BillOfMaterials_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related BillOfMaterials used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? BillOfMaterials_IsDeleted { get; set; }

    /// <summary>
    /// The facets loaded for this BillOfMaterialsItem. Use OfType to select a particular extension.
    /// </summary>
    [JsonIgnore]
    [PublishedIn(OpcenterApps.PICore, OpcenterApps.UDM)]
    public List<BillOfMaterialsItemFacet>? Facets
    {
        get => _facets;
        set => _facets = Facet<BillOfMaterialsItem>.Attach(this, value);
    }
}
