namespace Opcenter.Sdk.MasterData.Commands.Personnel;

/// <summary>
/// Creates a Person.
/// </summary>
[OpcenterApp(OpcenterApps.Personnel)]
public sealed class CreatePerson
    : AppCommandBase<CreatePerson, CreatePerson.Request, CreatePerson.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreatePerson(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreatePerson.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the Person. Maximum length: 255
        /// </param>
        public Request(string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
        }

        /// <summary>
        /// The natural key identifier of the Person. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The Image associated to the Person. Maximum length: Max
        /// </summary>
        public string? Image { get; init; }

        /// <summary>
        /// First Name of the Person. Maximum length: 255
        /// </summary>
        public string? FirstName { get; init; }

        /// <summary>
        /// Additional information on the Person. Maximum length: 255
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// Title of the Person. Maximum length: 255
        /// </summary>
        public string? Title { get; init; }

        /// <summary>
        /// Last Name of the Person. Maximum length: 255
        /// </summary>
        public string? LastName { get; init; }

        /// <summary>
        /// Full Name of the Person. Maximum length: 255
        /// </summary>
        public string? FullName { get; init; }

        /// <summary>
        /// Initials of the Person. Maximum length: 255
        /// </summary>
        public string? Initials { get; init; }

        /// <summary>
        /// Work e-mail address. Maximum length: 255
        /// </summary>
        public string? WorkEmail { get; init; }

        /// <summary>
        /// Personal e-mail address. Maximum length: 255
        /// </summary>
        public string? PersonalEmail { get; init; }

        /// <summary>
        /// Work mobile phone number. Maximum length: 255
        /// </summary>
        public string? WorkMobile { get; init; }

        /// <summary>
        /// Personal mobile phone number. Maximum length: 255
        /// </summary>
        public string? PersonalMobile { get; init; }

        /// <summary>
        /// Work phone number. Maximum length: 255
        /// </summary>
        public string? WorkPhone { get; init; }

        /// <summary>
        /// Home phone number. Maximum length: 255
        /// </summary>
        public string? HomePhone { get; init; }

        /// <summary>
        /// For future use. The language used by the Person. Maximum length: 255
        /// </summary>
        public string? Language { get; init; }

        /// <summary>
        /// For future use. The language used for data managed by the Person. Maximum length: 255
        /// </summary>
        public string? DataLanguage { get; init; }

        /// <summary>
        /// Birth Date of the Person.
        /// </summary>
        public DateTimeOffset? DateOfBirth { get; init; }

        /// <summary>
        /// The nationality of the Person. Maximum length: 255
        /// </summary>
        public string? Nationality { get; init; }

        /// <summary>
        /// The State where the Person lives. Maximum length: 255
        /// </summary>
        public string? State { get; init; }

        /// <summary>
        /// The City where the Person lives. Maximum length: 255
        /// </summary>
        public string? City { get; init; }

        /// <summary>
        /// The address of the Person. Maximum length: 255
        /// </summary>
        public string? Address { get; init; }

        /// <summary>
        /// The Zip Code of the Person. Maximum length: 255
        /// </summary>
        public string? ZipCode { get; init; }
    }

    /// <summary>
    /// The result returned by CreatePerson.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the Person.
        /// </summary>
        public Guid? PersonId { get; init; }
    }
}
