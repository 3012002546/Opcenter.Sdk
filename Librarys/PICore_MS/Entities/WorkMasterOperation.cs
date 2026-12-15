using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.PICore_MS.Entities;

/// <summary>
/// Represents a Work Master Operation. This entity can be used to configure the association between the Work
/// Master and an Operation or another Work Master.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class WorkMasterOperation : Entity<WorkMasterOperation>
{
    private List<WorkMasterOperationFacet>? _facets;

    /// <summary>
    /// The natural key identifier of the Work Master Operation. Maximum length: 255 Part of the logical key
    /// in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The Work Master the Work Master Operation is associated to.
    /// </summary>
    public WorkMaster? WorkMaster { get; set; }

    /// <summary>
    /// The name assigned to the Work Master Operation.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Work Master Operation.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The natural key identifier of the Work Master, which is associated to the parent Work Master.
    /// WorkMasterNId and OperationNId are mutually exclusive. Maximum length: 255
    /// </summary>
    public string? WorkMasterNId { get; set; }

    /// <summary>
    /// The revision of the Work Master, which is associated to the parent Work Master. This field is empty if
    /// the WorkMasterNId field is empty. If the WorkMasterNId field is not empty and this field is empty, the
    /// current revision of the Work Master is used.
    /// </summary>
    public string? WorkMasterRevision { get; set; }

    /// <summary>
    /// The natural key identifier of the Operation, which is associated to the parent Work Master.
    /// OperationNId and WorkMasterNId are mutually exclusive. Maximum length: 255
    /// </summary>
    public string? OperationNId { get; set; }

    /// <summary>
    /// The revision of the Operation, which is associated to the parent Work Master. This field is empty if
    /// the OperationNId field is empty. If the OperationNId field is not empty and this field is empty, the
    /// current revision of the Operation is used.
    /// </summary>
    public string? OperationRevision { get; set; }

    /// <summary>
    /// TRUE if you want the operation specifications, linked to the Work Master, to be available as Template
    /// and, at runtime, in order to be used as Requirements of a Work Order Operation. FALSE otherwise.
    /// Default: false
    /// </summary>
    public bool? AvailableAtRuntime { get; set; }

    /// <summary>
    /// TRUE if you want the Work Order Operation, which is the runtime instance of the Work Master Operation,
    /// to be planned by an APS in the context of the Work Order. FALSE otherwise.
    /// </summary>
    public bool? IsPlannable { get; set; }

    /// <summary>
    /// The estimated duration (in minutes) of the Work Master Operation.
    /// </summary>
    public int? EstimatedDuration { get; set; }

    /// <summary>
    /// The natural key identifier of the piece of Equipment, that is associated to the Work Master Operation.
    /// Maximum length: 255
    /// </summary>
    public string? EquipmentNId { get; set; }

    /// <summary>
    /// The natural key identifier of the State Machine to which the Status of the Work Master Operation
    /// belongs. Maximum length: 255
    /// </summary>
    public string? StateMachineNId { get; set; }

    /// <summary>
    /// Specifies in what order the Operation/Work Master is assigned to the Work Master. Default: 0
    /// </summary>
    public int? Sequence { get; set; }

    /// <summary>
    /// TRUE if you want the Work Order Operation, which is the runtime instance of the Work Master Operation,
    /// to take part in an automatic mechanism for status propagation in the context of the Work Order. FALSE
    /// otherwise. Default: false
    /// </summary>
    public bool? IsInExecutionPropagation { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by WorkMaster.
    /// </summary>
    public Guid? WorkMaster_Id { get; set; }

    /// <summary>
    /// The Opcenter OperationEquipmentSpecifications field.
    /// </summary>
    public List<OperationEquipmentSpecification>? OperationEquipmentSpecifications { get; set; }

    /// <summary>
    /// The Opcenter OperationParameterSpecifications field.
    /// </summary>
    public List<OperationParameterSpecification>? OperationParameterSpecifications { get; set; }

    /// <summary>
    /// The Opcenter OperationMaterialSpecifications field.
    /// </summary>
    public List<OperationMaterialSpecification>? OperationMaterialSpecifications { get; set; }

    /// <summary>
    /// The logical deletion value of the related WorkMaster used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? WorkMaster_IsDeleted { get; set; }

    /// <summary>
    /// The facets loaded for this WorkMasterOperation. Use OfType to select a particular extension.
    /// </summary>
    [JsonIgnore]
    [PublishedIn(OpcenterApps.PICore)]
    public List<WorkMasterOperationFacet>? Facets
    {
        get => _facets;
        set => _facets = Facet<WorkMasterOperation>.Attach(this, value);
    }
}
