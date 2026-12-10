using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.PRM_MS.Entities;

/// <summary>
/// Contains Segregation Tags assigned to the Person Group.
/// </summary>
[OpcenterApp(OpcenterApps.Personnel)]
public class PersonGroupSegregationTag : Entity<PersonGroupSegregationTag>
{
    /// <summary>
    /// The Name of the SegregationTag assigned to the Person Group. Maximum length: 255 Part of the logical
    /// key in the Opcenter model.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Describes the relationship between PersonGroup and PersonGroupSegregationTag entities. Part of the
    /// logical key in the Opcenter model.
    /// </summary>
    public PersonGroup? PersonGroup { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by PersonGroup.
    /// </summary>
    public Guid? PersonGroup_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related PersonGroup used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? PersonGroup_IsDeleted { get; set; }
}
