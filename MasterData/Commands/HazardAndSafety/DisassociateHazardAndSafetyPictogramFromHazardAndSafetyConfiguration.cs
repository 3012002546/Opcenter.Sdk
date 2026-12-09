namespace Opcenter.Sdk.MasterData.Commands.HazardAndSafety;

/// <summary>
/// Disassociates a Hazard And Safety Pictogram from a Hazard And Safety Configuration.
/// </summary>
[OpcenterApp(OpcenterApps.HazardAndSafety)]
public sealed class DisassociateHazardAndSafetyPictogramFromHazardAndSafetyConfiguration
    : AppCommandBase<DisassociateHazardAndSafetyPictogramFromHazardAndSafetyConfiguration, DisassociateHazardAndSafetyPictogramFromHazardAndSafetyConfiguration.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DisassociateHazardAndSafetyPictogramFromHazardAndSafetyConfiguration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DisassociateHazardAndSafetyPictogramFromHazardAndSafetyConfiguration.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="pictogramId">
        /// The primary key identifier of the Hazard And Safety Pictogram that will be disassociated from the
        /// Hazard And Safety Configuration.
        /// </param>
        /// <param name="configurationId">
        /// The primary key identifier of the Hazard And Safety Configuration from which the Hazard And Safety
        /// Pictogram will be disassociated.
        /// </param>
        public Request(Guid pictogramId, Guid configurationId)
        {
            PictogramId = pictogramId;
            ConfigurationId = configurationId;
        }

        /// <summary>
        /// The primary key identifier of the Hazard And Safety Pictogram that will be disassociated from the
        /// Hazard And Safety Configuration.
        /// </summary>
        public Guid PictogramId { get; }

        /// <summary>
        /// The primary key identifier of the Hazard And Safety Configuration from which the Hazard And Safety
        /// Pictogram will be disassociated.
        /// </summary>
        public Guid ConfigurationId { get; }
    }
}
