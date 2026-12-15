using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.CHR_OP.Entities;

/// <summary>
/// Contains general information of a Runtime Characteristc Representation
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public class RuntimeCharacteristicRepresentation : Entity<RuntimeCharacteristicRepresentation>
{
    /// <summary>
    /// Natural Identifier of the Runtime Characteristic Representation. Maximum length: 255 Part of the
    /// logical key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// Natural Identifier of the Characteristic Representation. Maximum length: 255
    /// </summary>
    public string? ChrReprNId { get; set; }

    /// <summary>
    /// Natural Identifier of the Characteristic Specification. Maximum length: 255
    /// </summary>
    public string? ChrSpecNId { get; set; }

    /// <summary>
    /// Revision of the Characteristic Specification. Maximum length: 255
    /// </summary>
    public string? ChrSpecRevision { get; set; }

    /// <summary>
    /// If true measurements can be skipped.
    /// </summary>
    public bool? CanBeSkipped { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public RuntimeCharacteristicRepresentationContainer? RuntimeChrReprContainer { get; set; }

    /// <summary>
    /// Unique identifier of the Characteristic Specification. Maximum length: 255
    /// </summary>
    public string? ChrSpecUId { get; set; }

    /// <summary>
    /// Label of the Runtime Characteristic Representation. Maximum length: 255
    /// </summary>
    public string? Label { get; set; }

    /// <summary>
    /// Revision of the Characteristic Representation. Maximum length: 255
    /// </summary>
    public string? ChrReprRevision { get; set; }

    /// <summary>
    /// Defines the logical link of the Runtime Characteristic Representation with an Electronic Signature
    /// Scenario.
    /// </summary>
    public global::Opcenter.Sdk.Librarys.ES_MS.Reading.ScenarioConfigurationValueType_Siemens_SimaticIT_MasterData_ES_MS_MSModel_Types? ScenarioConfiguration { get; set; }

    /// <summary>
    /// The natural identifier of the related Characteristic Representation Frequency. Maximum length: 255
    /// </summary>
    public string? ChrReprFrequencyNId { get; set; }

    /// <summary>
    /// The identifier of the related Operation. Maximum length: 255
    /// </summary>
    public string? ReferencedOperation { get; set; }

    /// <summary>
    /// Indicates how the inspection values are acquired at runtime, manually or in a Semi-Automatic mode.
    /// Allowed values are Manual or SemiAutomatic. Default: Manual
    /// </summary>
    public global::Opcenter.Sdk.Librarys.CHR_OP.Reading.AcquisitionBehaviour? AcquisitionBehaviour { get; set; }

    /// <summary>
    /// The lower tolerance value of Variable Characteristic based on the Referenced Material or on the
    /// Characteristic Specification (if value is not set on Referenced Material).
    /// </summary>
    public global::Opcenter.Sdk.Librarys.UDM_RF.Reading.QuantityType? LowerTolerance { get; set; }

    /// <summary>
    /// The upper tolerance value of Variable Characteristic based on the Referenced Material or on the
    /// Characteristic Specification (if value is not set on Referenced Material).
    /// </summary>
    public global::Opcenter.Sdk.Librarys.UDM_RF.Reading.QuantityType? UpperTolerance { get; set; }

    /// <summary>
    /// The nominal value of Variable Characteristic based on the Referenced Material or on the Characteristic
    /// Specification (if value is not set on Referenced Material).
    /// </summary>
    public global::Opcenter.Sdk.Librarys.UDM_RF.Reading.QuantityType? NominalValue { get; set; }

    /// <summary>
    /// The number of measurements to be taken for the sample.
    /// </summary>
    public int? ChrReprSampleSize { get; set; }

    /// <summary>
    /// Indicates whether the mandatory quality executions are completed. Default: false
    /// </summary>
    public bool? MandatoryExecutionsCompleted { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by RuntimeChrReprContainer.
    /// </summary>
    public Guid? RuntimeChrReprContainer_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related RuntimeChrReprContainer used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? RuntimeChrReprContainer_IsDeleted { get; set; }
}
