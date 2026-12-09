namespace Opcenter.Sdk.MasterData.Entitys.PRM_MS;

/// <summary>
/// Defines a Person
/// </summary>
[OpcenterApp(OpcenterApps.Personnel)]
public class Person : Entity<Person>
{
    /// <summary>
    /// The natural key identifier of the Person. Maximum length: 255 Part of the logical key in the Opcenter
    /// model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// First Name of the Person. Maximum length: 255
    /// </summary>
    public string? FirstName { get; set; }

    /// <summary>
    /// Additional information on the Person. Maximum length: 255
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Title of the Person. Maximum length: 255
    /// </summary>
    public string? Title { get; set; }

    /// <summary>
    /// Last Name of the Person. Maximum length: 255
    /// </summary>
    public string? LastName { get; set; }

    /// <summary>
    /// Full Name of the Person. Maximum length: 255
    /// </summary>
    public string? FullName { get; set; }

    /// <summary>
    /// Initials of the Person. Maximum length: 255
    /// </summary>
    public string? Initials { get; set; }

    /// <summary>
    /// Work e-mail address. Maximum length: 255
    /// </summary>
    public string? WorkEmail { get; set; }

    /// <summary>
    /// Personal e-mail address. Maximum length: 255
    /// </summary>
    public string? PersonalEmail { get; set; }

    /// <summary>
    /// Work mobile phone number. Maximum length: 255
    /// </summary>
    public string? WorkMobile { get; set; }

    /// <summary>
    /// Personal mobile phone number. Maximum length: 255
    /// </summary>
    public string? PersonalMobile { get; set; }

    /// <summary>
    /// Work phone number. Maximum length: 255
    /// </summary>
    public string? WorkPhone { get; set; }

    /// <summary>
    /// Home phone number. Maximum length: 255
    /// </summary>
    public string? HomePhone { get; set; }

    /// <summary>
    /// For future use. The language used by the Person. Maximum length: 255
    /// </summary>
    public string? Language { get; set; }

    /// <summary>
    /// For future use. The language used for data managed by the Person. Maximum length: 255
    /// </summary>
    public string? DataLanguage { get; set; }

    /// <summary>
    /// Date of Birth of the Person.
    /// </summary>
    public DateTimeOffset? DateOfBirth { get; set; }

    /// <summary>
    /// The nationality of the Person. Maximum length: 255
    /// </summary>
    public string? Nationality { get; set; }

    /// <summary>
    /// The State where the Person lives. Maximum length: 255
    /// </summary>
    public string? State { get; set; }

    /// <summary>
    /// The City where the Person lives. Maximum length: 255
    /// </summary>
    public string? City { get; set; }

    /// <summary>
    /// The address of the Person. Maximum length: 255
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// The Zip Code of the Person. Maximum length: 255
    /// </summary>
    public string? ZipCode { get; set; }

    /// <summary>
    /// The UserName of the UMC User associated to the Person. Maximum length: 255
    /// </summary>
    public string? UserName { get; set; }

    /// <summary>
    /// Flag indicating if unsegregated data can be viewed by the Person. Default: true
    /// </summary>
    public bool? CanViewUnsegregatedData { get; set; }

    /// <summary>
    /// Defines the Relationship between Persons and PersonGroups.
    /// </summary>
    public List<PersonGroup>? PersonGroups { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Image.
    /// </summary>
    public global::Opcenter.Sdk.MasterData.Entitys.Types.Foundation.File? Image_Id { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Image_Id.
    /// </summary>
    public Guid? Image_Id_Id { get; set; }

    /// <summary>
    /// The Opcenter PersonSegregationTags field.
    /// </summary>
    public List<PersonSegregationTag>? PersonSegregationTags { get; set; }
}
