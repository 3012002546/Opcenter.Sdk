namespace Opcenter.Sdk.MasterData.Commands.HazardAndSafety;

/// <summary>
/// Updates an existing Hazard And Safety Configuration.
/// </summary>
[OpcenterApp(OpcenterApps.HazardAndSafety)]
public sealed class UpdateHazardAndSafetyConfiguration
    : AppCommandBase<UpdateHazardAndSafetyConfiguration, UpdateHazardAndSafetyConfiguration.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateHazardAndSafetyConfiguration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateHazardAndSafetyConfiguration.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Hazard And Safety Configuration to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Hazard And Safety Configuration to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The name of the the Hazard And Safety Configuration to be updated. Maximum length: 255
        /// </summary>
        public string? Name { get; init; }
    }
}
