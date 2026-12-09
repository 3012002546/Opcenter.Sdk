namespace Opcenter.Sdk.MasterData.Entitys.PRM_MS;

/// <summary>
/// Contains Segregation Tags assigned to the Person.
/// </summary>
[OpcenterApp(OpcenterApps.Personnel)]
public class PersonSegregationTag : Entity<PersonSegregationTag>
{
    /// <summary>
    /// The Name of the SegregationTag assigned to the Person. Maximum length: 255 Part of the logical key in
    /// the Opcenter model.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Describes the relationship between Person and PersonTags entities. Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public Person? Person { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Person.
    /// </summary>
    public Guid? Person_Id { get; set; }
}
