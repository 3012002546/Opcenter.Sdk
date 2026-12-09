namespace Opcenter.Sdk.MasterData.Commands.HazardAndSafety;

/// <summary>
/// Creates a Hazard And Safety Configuration.
/// </summary>
[OpcenterApp(OpcenterApps.HazardAndSafety)]
public sealed class CreateHazardAndSafetyConfiguration
    : AppCommandBase<CreateHazardAndSafetyConfiguration, CreateHazardAndSafetyConfiguration.Request, CreateHazardAndSafetyConfiguration.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateHazardAndSafetyConfiguration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateHazardAndSafetyConfiguration.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural identidier of the Hazard And Safety Configuration. Maximum length: 255
        /// </param>
        /// <param name="revision">
        /// The Revision of the Hazard And Safety Configuration to be created. Maximum length: 255
        /// </param>
        public Request(string nId, string revision)
        {
            ArgumentNullException.ThrowIfNull(nId);
            ArgumentNullException.ThrowIfNull(revision);

            NId = nId;
            Revision = revision;
        }

        /// <summary>
        /// The natural identidier of the Hazard And Safety Configuration. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name of the Hazard And Safety Configuration. Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The Revision of the Hazard And Safety Configuration to be created. Maximum length: 255
        /// </summary>
        public string Revision { get; }
    }

    /// <summary>
    /// The result returned by CreateHazardAndSafetyConfiguration.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the HazardAndSafetyConfiguration.
        /// </summary>
        public Guid? HazardAndSafetyConfigurationId { get; init; }
    }
}
