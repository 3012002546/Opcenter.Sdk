using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.CHR_MS.Entities;

/// <summary>
/// Potential failure to be linked to Characteristic Specification.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public class CharacteristicFailureAssociation : Entity<CharacteristicFailureAssociation>
{
    /// <summary>
    /// Description of the Characteristic Failure Association.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Name of the Characteristic Failure Association.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Natural Identifier of the Characteristic Failure Association. Maximum length: 255
    /// </summary>
    public string? NId { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public CharacteristicSpecification? CharacteristicSpecification { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by CharacteristicSpecification.
    /// </summary>
    public Guid? CharacteristicSpecification_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related CharacteristicSpecification used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? CharacteristicSpecification_IsDeleted { get; set; }
}
