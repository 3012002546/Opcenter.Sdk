using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.CHR_OP.Entities;

/// <summary>
/// Measured value of a Runtime Characteristic Representation.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public class InspectionValue : Entity<InspectionValue>
{
    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public InspectionSample? InspectionSample { get; set; }

    /// <summary>
    /// The measured value of an Attribute Characteristic.
    /// </summary>
    public bool? MeasuredAttributeValue { get; set; }

    /// <summary>
    /// The measured value of a Variable Characteristic.
    /// </summary>
    public decimal? MeasuredVariableValue { get; set; }

    /// <summary>
    /// Natural identifier of the related Material Tracking Unit. Maximum length: 255
    /// </summary>
    public string? MTUNId { get; set; }

    /// <summary>
    /// Timestamp of the latest measured value.
    /// </summary>
    public DateTimeOffset? Timestamp { get; set; }

    /// <summary>
    /// The user who performed the last value update. Maximum length: 255
    /// </summary>
    public string? User { get; set; }

    /// <summary>
    /// Natural identifier of the associated failure. Maximum length: 255
    /// </summary>
    public string? FailureNId { get; set; }

    /// <summary>
    /// Revision of the associated Failure. Maximum length: 255
    /// </summary>
    public string? FailureRevision { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public global::Opcenter.Sdk.Librarys.CHR_MS.Reading.CharacteristicType? CharacteristicType { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by InspectionSample.
    /// </summary>
    public Guid? InspectionSample_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related InspectionSample used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? InspectionSample_IsDeleted { get; set; }
}
