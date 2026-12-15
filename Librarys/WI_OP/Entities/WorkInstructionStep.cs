using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.WI_OP.Entities;

/// <summary>
/// Defines a Step of a Work Instruction Section at runtime.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public class WorkInstructionStep : Entity<WorkInstructionStep>
{
    /// <summary>
    /// The natural key identifier of the Work Instruction Step. Maximum length: 255 Part of the logical key
    /// in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The title of the Work Instruction Step. Maximum length: 255
    /// </summary>
    public string? Title { get; set; }

    /// <summary>
    /// Indicates the instance number.
    /// </summary>
    public int? InstanceNumber { get; set; }

    /// <summary>
    /// Contains the rich text markup of the Work Instruction Step. Maximum length: 2147483647
    /// </summary>
    public string? Instructions { get; set; }

    /// <summary>
    /// Indicates the acknowledgement / confirmation date and time of the Work Instruction Step.
    /// </summary>
    public DateTimeOffset? AcknowledgeOn { get; set; }

    /// <summary>
    /// Indicates the name of the user who acknowledges / confirms the Work Instruction Step. Maximum length:
    /// 255
    /// </summary>
    public string? CompletedBy { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public WorkInstructionSection? WorkInstructionSection { get; set; }

    /// <summary>
    /// A progression of integral numbers of the Work Instruction Step.
    /// </summary>
    public int? Sequence { get; set; }

    /// <summary>
    /// Flag indicating whether the completed Work Instruction Step needs to be reviewed (True) or not
    /// (False).
    /// </summary>
    public bool? IsSignaturePending { get; set; }

    /// <summary>
    /// The primary key identifier of Scenario Instance linked to the Work Instruction Step.
    /// </summary>
    public Guid? ScenarioInstanceId { get; set; }

    /// <summary>
    /// Defines the logical link of the Step with an Electronic Signature Scenario.
    /// </summary>
    public global::Opcenter.Sdk.Librarys.ES_MS.Reading.ScenarioConfigurationValueType_Siemens_SimaticIT_MasterData_ES_MS_MSModel_Types? ScenarioConfiguration { get; set; }

    /// <summary>
    /// - Default: false
    /// </summary>
    public bool? AvoidAcknowledge { get; set; }

    /// <summary>
    /// Indicates the type of the Work Instruction Step, can be Acknowledge or DataCollection.
    /// </summary>
    public global::Opcenter.Sdk.Librarys.WI_OP.Reading.WorkInstructionStepType? Type { get; set; }

    /// <summary>
    /// Flag indicating whether the Work Instruction Step has been completed (True) or not (False). Default:
    /// false
    /// </summary>
    public bool? IsCompleted { get; set; }

    /// <summary>
    /// The Opcenter Items field.
    /// </summary>
    public List<WorkInstructionStepItem>? Items { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by WorkInstructionSection.
    /// </summary>
    public Guid? WorkInstructionSection_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related WorkInstructionSection used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? WorkInstructionSection_IsDeleted { get; set; }
}
