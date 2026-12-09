namespace Opcenter.Sdk.ReferenceData.Commands.Configuration;

/// <summary>
/// Adds a configuration domain in the Configuration App.
/// </summary>
[OpcenterApp(OpcenterApps.Configuration)]
public sealed class AddConfigurationAppDomain
    : AppCommandBase<AddConfigurationAppDomain, AddConfigurationAppDomain.Request, AddConfigurationAppDomain.Response>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public AddConfigurationAppDomain(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input for the Configuration App command AddConfigurationAppDomain.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required configuration domain identifier.
        /// </summary>
        /// <param name="nId">
        /// The Opcenter NId value.
        /// </param>
        public Request(string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);
            NId = nId;
        }

        /// <summary>
        /// The natural identifier of the domain, for example QualityIntegration. Maximum length is 255.
        /// </summary>
        public string NId { get; init; }

        /// <summary>
        /// The name of the domain, for example, Opcenter Laboratory Integration. Maximum length is 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the domain, for example, Opcenter Laboratory 8.1 Integration with
        /// Opcenter EX PR for At-line Testing of Materials. Maximum length is 255.
        /// </summary>
        public string? Description { get; init; }
    }

    /// <summary>
    /// Output of the Configuration App command AddConfigurationAppDomain.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The identifier of the domain.
        /// </summary>
        public Guid? ConfigurationAppDomainId { get; init; }
    }
}
