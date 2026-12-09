namespace Opcenter.Sdk.MasterData.Commands.HazardAndSafety;

/// <summary>
/// Creates a new Pictogram of Configuration.
/// </summary>
[OpcenterApp(OpcenterApps.HazardAndSafety)]
public sealed class CreatePictogramOfConfiguration
    : AppCommandBase<CreatePictogramOfConfiguration, CreatePictogramOfConfiguration.Request, CreatePictogramOfConfiguration.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreatePictogramOfConfiguration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreatePictogramOfConfiguration.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="sequence">
        /// This value denotes the order in which the Pictograms of Configuration are displayed when the
        /// related Hazard And Safety Configuration is displayed on the user interface.
        /// </param>
        public Request(int sequence)
        {
            Sequence = sequence;
        }

        /// <summary>
        /// This value denotes the order in which the Pictograms of Configuration are displayed when the
        /// related Hazard And Safety Configuration is displayed on the user interface.
        /// </summary>
        public int Sequence { get; }
    }

    /// <summary>
    /// The result returned by CreatePictogramOfConfiguration.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the created Pictogram of Configuration.
        /// </summary>
        public Guid? PictogramOfConfigurationId { get; init; }
    }
}
