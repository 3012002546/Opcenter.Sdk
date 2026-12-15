using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.UDM_RF;

namespace Opcenter.Sdk.Librarys.PIInterop_OP.Entities;

/// <summary>
/// Represents a custom property of the operation. The property extends the operation data, storing
/// information.
/// </summary>
[OpcenterApp(OpcenterApps.PIInteroperability)]
public class InteroperabilityDataProperty : Entity<InteroperabilityDataProperty>
{
    /// <summary>
    /// The natural identifier of the Property. Maximum length: 255
    /// </summary>
    public string? PropertyNId { get; set; }

    /// <summary>
    /// The natural key identifier of the Unit of Measure used to express the PropertyValue. Maximum length:
    /// 255
    /// </summary>
    public string? PropertyUoMNId { get; set; }

    /// <summary>
    /// The value of the Property. Maximum length: 512
    /// </summary>
    public string? PropertyValue { get; set; }

    /// <summary>
    /// The InteroperabilityData Entity the property is assigned to.
    /// </summary>
    public InteroperabilityData? InteroperabilityData { get; set; }

    /// <summary>
    /// The type of the PropertyValue.
    /// </summary>
    public SupportedTypes? PropertyType { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by InteroperabilityData.
    /// </summary>
    public Guid? InteroperabilityData_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related InteroperabilityData used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? InteroperabilityData_IsDeleted { get; set; }
}
