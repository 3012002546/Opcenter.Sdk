namespace Opcenter.Sdk.MasterData.Commands.HazardAndSafety;

/// <summary>
/// Associates a Hazard And Safety Pictogram to a Hazard And Safety Configuration.
/// </summary>
[OpcenterApp(OpcenterApps.HazardAndSafety)]
public sealed class AssociateHazardAndSafetyPictogramToHazardAndSafetyConfiguration
    : AppCommandBase<AssociateHazardAndSafetyPictogramToHazardAndSafetyConfiguration, AssociateHazardAndSafetyPictogramToHazardAndSafetyConfiguration.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AssociateHazardAndSafetyPictogramToHazardAndSafetyConfiguration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AssociateHazardAndSafetyPictogramToHazardAndSafetyConfiguration.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="pictogramId">
        /// The primary key identifier of the Hazard And Safety Pictogram that will be associated to the
        /// Hazard And Safety Configuration.
        /// </param>
        /// <param name="configurationId">
        /// The primary key identifier of the Hazard And Safety Configuration to which the Hazard And Safety
        /// Pictogram will be associated.
        /// </param>
        /// <param name="sequence">
        /// This value denotes the order in which the Pictograms of Configuration are displayed when the
        /// related Hazard And Safety Configuration is displayed on the user interface.
        /// </param>
        public Request(Guid pictogramId, Guid configurationId, int sequence)
        {
            PictogramId = pictogramId;
            ConfigurationId = configurationId;
            Sequence = sequence;
        }

        /// <summary>
        /// The primary key identifier of the Hazard And Safety Pictogram that will be associated to the
        /// Hazard And Safety Configuration.
        /// </summary>
        public Guid PictogramId { get; }

        /// <summary>
        /// The primary key identifier of the Hazard And Safety Configuration to which the Hazard And Safety
        /// Pictogram will be associated.
        /// </summary>
        public Guid ConfigurationId { get; }

        /// <summary>
        /// This value denotes the order in which the Pictograms of Configuration are displayed when the
        /// related Hazard And Safety Configuration is displayed on the user interface.
        /// </summary>
        public int Sequence { get; }
    }
}
