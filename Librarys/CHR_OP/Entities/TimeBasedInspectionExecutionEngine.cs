using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.CHR_OP.Entities;

/// <summary>
/// The Inspection Execution Engine of TimeBased Runtime Characteristic Representation.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public class TimeBasedInspectionExecutionEngine : Entity<TimeBasedInspectionExecutionEngine>
{
    /// <summary>
    /// The NId of the Material. Maximum length: 255
    /// </summary>
    public string? MaterialNId { get; set; }

    /// <summary>
    /// The revision of the Material. Maximum length: 255
    /// </summary>
    public string? MaterialRevision { get; set; }

    /// <summary>
    /// The identifier of the Operation. Maximum length: 255
    /// </summary>
    public string? ReferencedOperation { get; set; }

    /// <summary>
    /// The NId of the Characteristic Representation. Maximum length: 255
    /// </summary>
    public string? CharacteristicRepresentationNId { get; set; }

    /// <summary>
    /// The revision of the Characteristic Representation. Maximum length: 255
    /// </summary>
    public string? CharacteristicRepresentationRevision { get; set; }

    /// <summary>
    /// The NId of the Characteristic Representation Frequency. Maximum length: 255
    /// </summary>
    public string? CharacteristicRepresentationFrequency { get; set; }

    /// <summary>
    /// The schedule at which the Inspection will be executed, when the Frequency is selected as Time Based.
    /// Maximum length: 255
    /// </summary>
    public string? ScheduleMode { get; set; }

    /// <summary>
    /// The countdown timer which indicates that after this value the timer will expire.
    /// </summary>
    public int? MandatoryInspectionWarningValue { get; set; }

    /// <summary>
    /// The Unit of Measure for the Mandatory Inspection Warning. It can be minute, hour or day. Maximum
    /// length: 255
    /// </summary>
    public string? MandatoryInspectionWarningUoM { get; set; }

    /// <summary>
    /// The timer is active or expired.
    /// </summary>
    public string? State { get; set; }

    /// <summary>
    /// The current date time.
    /// </summary>
    public DateTimeOffset? LastTimerExpiration { get; set; }

    /// <summary>
    /// The LastTimerExpiration plus the Frequency Value.
    /// </summary>
    public DateTimeOffset? CurrentTimerExpiration { get; set; }

    /// <summary>
    /// The NId of the Equipment. Maximum length: 255
    /// </summary>
    public string? EquipmentNId { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public PartBasedInspectionExecutionCriteria? TimeBasedInspectionExecutionCriteria { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public List<PartBasedChrReprContainer>? Containers { get; set; }

    /// <summary>
    /// The time at which the Quality Execution is paused.
    /// </summary>
    public DateTimeOffset? PauseTime { get; set; }

    /// <summary>
    /// The time at which the Quality Execution is resumed.
    /// </summary>
    public DateTimeOffset? ResumeTime { get; set; }

    /// <summary>
    /// The identifier of the related Work Order if any. Maximum length: 255
    /// </summary>
    public string? ReferencedWorkOrder { get; set; }

    /// <summary>
    /// The identifier of the related Inspection Order if any. Maximum length: 255
    /// </summary>
    public string? InspectionOrder { get; set; }

    /// <summary>
    /// The identifier of the related Inspection Order Operation if any. Maximum length: 255
    /// </summary>
    public string? InspectionOrderOperation { get; set; }

    /// <summary>
    /// The Value of the Characteristic Representation Frequency.
    /// </summary>
    public decimal? CharacteristicRepresentationFrequencyValue { get; set; }

    /// <summary>
    /// The Counter Value. It can be either 0 or 1
    /// </summary>
    public int? ExpectedQualityExecution { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by TimeBasedInspectionExecutionCriteria.
    /// </summary>
    public Guid? TimeBasedInspectionExecutionCriteria_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related TimeBasedInspectionExecutionCriteria used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? TimeBasedInspectionExecutionCriteria_IsDeleted { get; set; }
}
