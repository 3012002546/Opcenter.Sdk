namespace Opcenter.Sdk.MasterData.Commands.HazardAndSafety;

/// <summary>
/// Links an Entity to the HazardAndSafetyConfiguration.
/// </summary>
[OpcenterApp(OpcenterApps.HazardAndSafety)]
public sealed class LinkHazardAndSafetyConfiguration
    : AppCommandBase<LinkHazardAndSafetyConfiguration, LinkHazardAndSafetyConfiguration.Request, LinkHazardAndSafetyConfiguration.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public LinkHazardAndSafetyConfiguration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for LinkHazardAndSafetyConfiguration.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="configurationNId">
        /// The natural key identifier of the HazardAndSafetyConfiguration. Maximum length: 255
        /// </param>
        /// <param name="linkedEntityType">
        /// The type of the Linked Entity. Maximum length: 255
        /// </param>
        /// <param name="linkedEntityId">
        /// The Id of the Linked Entity.
        /// </param>
        /// <param name="configurationRevision">
        /// The revision of the HazardAndSafetyConfiguration. Maximum length: 255
        /// </param>
        public Request(
            string configurationNId,
            string linkedEntityType,
            Guid linkedEntityId,
            string configurationRevision)
        {
            ArgumentNullException.ThrowIfNull(configurationNId);
            ArgumentNullException.ThrowIfNull(linkedEntityType);
            ArgumentNullException.ThrowIfNull(configurationRevision);

            ConfigurationNId = configurationNId;
            LinkedEntityType = linkedEntityType;
            LinkedEntityId = linkedEntityId;
            ConfigurationRevision = configurationRevision;
        }

        /// <summary>
        /// The natural key identifier of the HazardAndSafetyConfiguration. Maximum length: 255
        /// </summary>
        public string ConfigurationNId { get; }

        /// <summary>
        /// The type of the Linked Entity. Maximum length: 255
        /// </summary>
        public string LinkedEntityType { get; }

        /// <summary>
        /// The Id of the Linked Entity.
        /// </summary>
        public Guid LinkedEntityId { get; }

        /// <summary>
        /// The revision of the HazardAndSafetyConfiguration. Maximum length: 255
        /// </summary>
        public string ConfigurationRevision { get; }
    }

    /// <summary>
    /// The result returned by LinkHazardAndSafetyConfiguration.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new ConfigurationEntityLink.
        /// </summary>
        public Guid? ConfigurationEntitLinkId { get; init; }
    }
}
