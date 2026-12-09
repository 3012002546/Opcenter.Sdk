namespace Opcenter.Sdk.MasterData.Entitys.PRM_MS;

/// <summary>
/// Defines a Group of Persons.
/// </summary>
[OpcenterApp(OpcenterApps.Personnel)]
public class PersonGroup : Entity<PersonGroup>
{
    /// <summary>
    /// The natural key identifier of the Person Group Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// Name of the Person Group. Maximum length: 255
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Person Group. Maximum length: 255
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The Opcenter PersonGroupSegregationTags field.
    /// </summary>
    public List<PersonGroupSegregationTag>? PersonGroupSegregationTags { get; set; }

    /// <summary>
    /// The Opcenter Persons field.
    /// </summary>
    public List<Person>? Persons { get; set; }
}
