namespace Opcenter.Sdk.MasterData.Commands.Personnel;

/// <summary>
/// Creates a Person Group.
/// </summary>
[OpcenterApp(OpcenterApps.Personnel)]
public sealed class CreatePersonGroup
    : AppCommandBase<CreatePersonGroup, CreatePersonGroup.Request, CreatePersonGroup.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreatePersonGroup(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreatePersonGroup.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the Person Group. Maximum length: 255
        /// </param>
        public Request(string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
        }

        /// <summary>
        /// The natural key identifier of the Person Group. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// Name of the Person Group. Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Person Group. Maximum length: 255
        /// </summary>
        public string? Description { get; init; }
    }

    /// <summary>
    /// The result returned by CreatePersonGroup.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the PersonGroup.
        /// </summary>
        public Guid? PersonGroupId { get; init; }
    }
}
