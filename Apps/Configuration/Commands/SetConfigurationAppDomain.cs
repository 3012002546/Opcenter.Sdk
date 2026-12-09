using Opcenter.Sdk.Apps.Configuration.Commands.Base;

namespace Opcenter.Sdk.Apps.Configuration.Commands;

/// <summary>
/// Lets you edit the domain related details, where a domain is a topic for which configuration is
/// being done.
/// </summary>
public sealed class SetConfigurationAppDomain : ConfigurationCommandBase<SetConfigurationAppDomain, SetConfigurationAppDomainRequest, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public SetConfigurationAppDomain(object? parameters = null) : base(parameters)
    {
    }
}

/// <summary>
/// Input for the Configuration App command SetConfigurationAppDomain.
/// </summary>
public sealed class SetConfigurationAppDomainRequest
{
    /// <summary>
    /// Creates the SetConfigurationAppDomainRequest payload with its required fields.
    /// </summary>
    /// <param name="id">
    /// The Opcenter Id value.
    /// </param>
    public SetConfigurationAppDomainRequest(Guid id)
    {
        Id = id;
    }

    /// <summary>
    /// The identifier of the domain, for example QualityIntegration.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// The name of the domain, for example, Opcenter Laboratory Integration. Maximum length is 255.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// Additional information on the domain, for example, Opcenter Laboratory Integration with
    /// Opcenter EX PR for At-line Testing of Materials. Maximum length is 255.
    /// </summary>
    public string? Description { get; init; }
}
