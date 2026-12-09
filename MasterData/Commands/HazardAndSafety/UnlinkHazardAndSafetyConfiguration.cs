namespace Opcenter.Sdk.MasterData.Commands.HazardAndSafety;

/// <summary>
/// Removes the link between a certain Entity and the HazardAndSafetyConfiguration.
/// </summary>
[OpcenterApp(OpcenterApps.HazardAndSafety)]
public sealed class UnlinkHazardAndSafetyConfiguration
    : AppCommandBase<UnlinkHazardAndSafetyConfiguration, UnlinkHazardAndSafetyConfiguration.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UnlinkHazardAndSafetyConfiguration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UnlinkHazardAndSafetyConfiguration.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="configurationEntitLinkId">
        /// The primary key identifier of the new ConfigurationEntityLink.
        /// </param>
        public Request(Guid configurationEntitLinkId)
        {
            ConfigurationEntitLinkId = configurationEntitLinkId;
        }

        /// <summary>
        /// The primary key identifier of the new ConfigurationEntityLink.
        /// </summary>
        public Guid ConfigurationEntitLinkId { get; }
    }
}
