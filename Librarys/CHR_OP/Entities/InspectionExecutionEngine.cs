using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.CHR_OP.Entities;

/// <summary>
/// [Temporary] The Inspection Execution Engine of Runtime Characteristic Representation.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public class InspectionExecutionEngine : Entity<InspectionExecutionEngine>
{
    /// <summary>
    /// The natural identifier of the related Material. Maximum length: 255
    /// </summary>
    public string? MaterialNId { get; set; }

    /// <summary>
    /// The revision of the related Material. Maximum length: 255
    /// </summary>
    public string? MaterialRevision { get; set; }

    /// <summary>
    /// The identifier of the related Operation. Maximum length: 255
    /// </summary>
    public string? ReferencedOperation { get; set; }

    /// <summary>
    /// The natural identifier of the related Characteristic Representation. Maximum length: 255
    /// </summary>
    public string? CharacteristicRepresentationNId { get; set; }

    /// <summary>
    /// The revision of the related Characteristic Representation. Maximum length: 255
    /// </summary>
    public string? CharacteristicRepresentationRevision { get; set; }

    /// <summary>
    /// The natural identifier of the related Characteristic Representation Frequency. Maximum length: 255
    /// </summary>
    public string? CharacteristicRepresentationFrequency { get; set; }

    /// <summary>
    /// The natural identifier of the related Equipment. Maximum length: 255
    /// </summary>
    public string? EquipmentNId { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public PartBasedInspectionExecutionCriteria? InspectionExecutionCriteria { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public List<PartBasedChrReprContainer>? Containers { get; set; }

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
    /// The value of the related Characteristic Representation Frequency.
    /// </summary>
    public decimal? CharacteristicRepresentationFrequencyValue { get; set; }

    /// <summary>
    /// The number of Characteristic Representation to be executed.
    /// </summary>
    public int? CharacteristicRepresentationRuntimeNumber { get; set; }

    /// <summary>
    /// The remaining number of quantity produced.
    /// </summary>
    public decimal? ActualCounter { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by InspectionExecutionCriteria.
    /// </summary>
    public Guid? InspectionExecutionCriteria_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related InspectionExecutionCriteria used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? InspectionExecutionCriteria_IsDeleted { get; set; }
}
