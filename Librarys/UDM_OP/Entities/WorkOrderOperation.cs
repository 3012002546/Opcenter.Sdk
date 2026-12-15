using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.UDM_RF.Reading;

namespace Opcenter.Sdk.Librarys.UDM_OP.Entities;

/// <summary>
/// Describes a Work Order Operation.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public class WorkOrderOperation : Entity<WorkOrderOperation>
{
    private List<WorkOrderOperationFacet>? _facets;

    /// <summary>
    /// The name assigned to the Work Order Operation.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Work Order Operation.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The sequence number of the Work Order Operation.
    /// </summary>
    public int? Sequence { get; set; }

    /// <summary>
    /// The natural key identifier of the Operation related to the Work Order Operation. Maximum length: 255
    /// </summary>
    public string? OperationNId { get; set; }

    /// <summary>
    /// The revision of the Operation related to the Work Order Operation.
    /// </summary>
    public string? OperationRevision { get; set; }

    /// <summary>
    /// The natural key identifier of the Equipment. Maximum length: 255
    /// </summary>
    public string? EquipmentNId { get; set; }

    /// <summary>
    /// The status of the Work Order Operation.
    /// </summary>
    public StatusType? Status { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public WorkOrder? WorkOrder { get; set; }

    /// <summary>
    /// The natural key identifier of the Work Order Operation. Maximum length: 255 Part of the logical key in
    /// the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter UserFields field.
    /// </summary>
    [PublishedIn(OpcenterApps.SBTask, OpcenterApps.UDM)]
    public List<WorkOrderOperationUserField>? UserFields { get; set; }

    /// <summary>
    /// The Opcenter WorkOrderOperationMaterialRequirements field.
    /// </summary>
    [PublishedIn(OpcenterApps.MaterialIssuing, OpcenterApps.PICore, OpcenterApps.SBTask, OpcenterApps.UDM)]
    public List<WorkOrderOperationMaterialRequirement>? WorkOrderOperationMaterialRequirements { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by WorkOrder.
    /// </summary>
    public Guid? WorkOrder_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the parent Work Order used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? WorkOrder_IsDeleted { get; set; }

    /// <summary>
    /// The facets loaded for this WorkOrderOperation. Use OfType to select a particular extension.
    /// </summary>
    [JsonIgnore]
    [PublishedIn(OpcenterApps.MaterialIssuing, OpcenterApps.OPCUAHandshakeForPR, OpcenterApps.PICore, OpcenterApps.SBTask, OpcenterApps.Sampling, OpcenterApps.UDM)]
    public List<WorkOrderOperationFacet>? Facets
    {
        get => _facets;
        set => _facets = Facet<WorkOrderOperation>.Attach(this, value);
    }
}
