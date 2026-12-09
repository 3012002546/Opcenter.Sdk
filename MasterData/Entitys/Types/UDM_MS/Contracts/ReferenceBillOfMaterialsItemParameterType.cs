namespace Opcenter.Sdk.MasterData.Entitys.Types.UDM_MS.Contracts;

/// <summary>
/// Defines the fields of the Bill of Materials Item.
/// </summary>
public class ReferenceBillOfMaterialsItemParameterType
{
    /// <summary>
    /// The natural key identifier of the Bill of Materials Item. Maximum length: 255
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The natural key identifier of the Material. Maximum length: 255
    /// </summary>
    public string? MaterialNId { get; set; }

    /// <summary>
    /// The natural key identifier of the Unit of Measure related to the BoM Item. Maximum length: 255
    /// </summary>
    public string? UoMNId { get; set; }

    /// <summary>
    /// The value of the Quantity.
    /// </summary>
    public decimal? QuantityValue { get; set; }

    /// <summary>
    /// The name assigned to the Bill of Materials Item. Maximum length: 255.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Bill of Materials Item. Maximum length: 512.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// If set to True, indicates the group of BoM Items currently used among the alternative groups, for a
    /// specific BoM element.
    /// </summary>
    public bool AlternativeIsSelected { get; set; }

    /// <summary>
    /// The specific element inside a Bill of Materials, for which one or more alternative can be defined.
    /// </summary>
    public int AlternativeElement { get; set; }

    /// <summary>
    /// Collection of BoM Items to be used as alternatives for a specific BoM element
    /// </summary>
    public int AlternativeGroup { get; set; }

    /// <summary>
    /// The revision of the Material. Maximum length: 128.
    /// </summary>
    public string? MaterialRevision { get; set; }

    /// <summary>
    /// The sequence number of the Bill of Materials Item.
    /// </summary>
    public int? Sequence { get; set; }

    /// <summary>
    /// The natural key identifier of the Operation. Maximum length: 255
    /// </summary>
    public string? OperationNId { get; set; }

    /// <summary>
    /// The revision of the Operation. Maximum length: 128.
    /// </summary>
    public string? OperationRevision { get; set; }

    /// <summary>
    /// [Deprecated in 4.2 - Use MaterialGroupNId parameter] The primary key identifier of the Material Group.
    /// </summary>
    public Guid? MaterialGroupId { get; set; }

    /// <summary>
    /// Indicates if the Material specified can be used as it is.
    /// </summary>
    public global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.LinkType UseBillOfMaterials { get; set; }

    /// <summary>
    /// The natural key identifier of the Material Group NId related to the Bill of Materials Item. Maximum
    /// length: 255
    /// </summary>
    public string? MaterialGroupNId { get; set; }
}
