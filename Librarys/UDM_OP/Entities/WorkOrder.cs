using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.UDM_RF.Reading;

namespace Opcenter.Sdk.Librarys.UDM_OP.Entities;

/// <summary>
/// Describes a Work Order.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public class WorkOrder : Entity<WorkOrder>
{
    private List<WorkOrderFacet>? _facets;

    /// <summary>
    /// The natural key identifier of the Work Order. Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The natural key identifier of the Work Order Template used to create the Work Order. The Default
    /// template is used whenever a template is not specified. Maximum length: 255
    /// </summary>
    public string? TemplateNId { get; set; }

    /// <summary>
    /// The name assigned to the Work Order.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Work Order.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The status of the Work Order.
    /// </summary>
    public StatusType? Status { get; set; }

    /// <summary>
    /// The natural key identifier of the Material to be produced by the Work Order. Maximum length: 255
    /// </summary>
    public string? MaterialNId { get; set; }

    /// <summary>
    /// The revision of the Material to be produced by the Work Order.
    /// </summary>
    public string? MaterialRevision { get; set; }

    /// <summary>
    /// The quantity of Material to be produced by the Work Order.
    /// </summary>
    public global::Opcenter.Sdk.Librarys.UDM_RF.Reading.QuantityType? Quantity { get; set; }

    /// <summary>
    /// The natural key identifier of the Bill of Materials related to the Work Order. Maximum length: 255
    /// </summary>
    public string? BillOfMaterialsNId { get; set; }

    /// <summary>
    /// The revision of the Bill of Materials related to the Work Order.
    /// </summary>
    public string? BillOfMaterialsRevision { get; set; }

    /// <summary>
    /// The natural key identifier of the Equipment. Maximum length: 255
    /// </summary>
    public string? EquipmentNId { get; set; }

    /// <summary>
    /// The natural key identifier of the Material Lot. Maximum length: 255
    /// </summary>
    public string? LotNId { get; set; }

    /// <summary>
    /// The Opcenter UserFields field.
    /// </summary>
    [PublishedIn(OpcenterApps.SBTask, OpcenterApps.UDM)]
    public List<WorkOrderUserField>? UserFields { get; set; }

    /// <summary>
    /// The Opcenter WorkOrderOperations field.
    /// </summary>
    [PublishedIn(OpcenterApps.MaterialIssuing, OpcenterApps.OPCUAHandshakeForPR, OpcenterApps.PICore, OpcenterApps.SBTask, OpcenterApps.Sampling, OpcenterApps.UDM)]
    public List<WorkOrderOperation>? WorkOrderOperations { get; set; }

    /// <summary>
    /// The facets loaded for this WorkOrder. Use OfType to select a particular extension.
    /// </summary>
    [JsonIgnore]
    [PublishedIn(OpcenterApps.MaterialIssuing, OpcenterApps.OPCUAHandshakeForPR, OpcenterApps.PICore, OpcenterApps.SBTask, OpcenterApps.Sampling, OpcenterApps.UDM)]
    public List<WorkOrderFacet>? Facets
    {
        get => _facets;
        set => _facets = Facet<WorkOrder>.Attach(this, value);
    }
}
