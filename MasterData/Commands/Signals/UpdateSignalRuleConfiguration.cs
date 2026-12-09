namespace Opcenter.Sdk.MasterData.Commands.Signals;

/// <summary>
/// Updates a Signal Rule Configuration.
/// </summary>
[OpcenterApp(OpcenterApps.Signals)]
public sealed class UpdateSignalRuleConfiguration
    : AppCommandBase<UpdateSignalRuleConfiguration, UpdateSignalRuleConfiguration.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateSignalRuleConfiguration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateSignalRuleConfiguration.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Signal Rule Configuration to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Signal Rule Configuration to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The Signal Rule Configuration json structure. Maximum length: 2147483647
        /// </summary>
        public string? ConfigurationJson { get; init; }

        /// <summary>
        /// The Signal Rule Configuration json structure used to construct the UI. Maximum length: 2147483647
        /// </summary>
        public string? ConfigurationUIJson { get; init; }
    }
}
