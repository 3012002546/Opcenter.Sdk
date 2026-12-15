using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.BPF_OP.Reading;

namespace Opcenter.Sdk.Librarys.BPF_OP.Entities;

/// <summary>
/// FOR INTERNAL USE ONLY. A private Work Process Flow Element.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public class WorkProcessElement : Entity<WorkProcessElement>
{
    /// <summary>
    /// The natural key identifier of the Work Process Flow Element. Maximum length: 255 Part of the logical
    /// key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// A navigation property to access the related entity. Part of the logical key in the Opcenter model.
    /// </summary>
    public WorkProcessModel? Model { get; set; }

    /// <summary>
    /// The natural key identifier of the executable entity (such as Task Definition). Maximum length: 255
    /// </summary>
    public string? DefinitionNId { get; set; }

    /// <summary>
    /// The revision of the executable entity (such as Task Definition). Maximum length: 255
    /// </summary>
    public string? DefinitionRevision { get; set; }

    /// <summary>
    /// The definition of the BPMN standard loop.
    /// </summary>
    public WorkProcessElementLoopCharacteristics_Siemens_SimaticIT_OperationalData_BPF_OP_OPModel_Types? LoopCharacteristics { get; set; }

    /// <summary>
    /// The name assigned to the Work Process Flow Element. Maximum length: 255
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The way the executable entity (such as Task Definition) will be created.
    /// </summary>
    public ActivityBehaviorEnum? ActivityBehavior { get; set; }

    /// <summary>
    /// The natural key identifier of the default sequence flow. Maximum length: 255
    /// </summary>
    public string? DefaultExitNId { get; set; }

    /// <summary>
    /// The way the Work Process continues after the executable entity (such as Task Definition) has been
    /// created.
    /// </summary>
    public ActivityContinuationEnum? ActivityContinuation { get; set; }

    /// <summary>
    /// The way the Timer Event element can be configured.
    /// </summary>
    public TimerEventDefinitionTypeEnum? TimerEventDefinitionType { get; set; }

    /// <summary>
    /// DEPRECATED PROPERTY. Maximum length: 30
    /// </summary>
    public string? TimerEventDefinition { get; set; }

    /// <summary>
    /// The BPMN element type. Default: Unknown
    /// </summary>
    public global::Opcenter.Sdk.Librarys.BPF_OP.Reading.ElementTypeEnum? ElementType { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Model.
    /// </summary>
    public Guid? Model_Id { get; set; }

    /// <summary>
    /// The Opcenter Outgoing field.
    /// </summary>
    public List<WorkProcessLink>? Outgoing { get; set; }

    /// <summary>
    /// The Opcenter Incoming field.
    /// </summary>
    public List<WorkProcessLink>? Incoming { get; set; }

    /// <summary>
    /// The logical deletion value of the related WorkProcessModel used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? Model_IsDeleted { get; set; }
}
