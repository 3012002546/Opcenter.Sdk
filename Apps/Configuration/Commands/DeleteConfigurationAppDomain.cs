using Opcenter.Sdk.Apps.Configuration.Commands.Base;

namespace Opcenter.Sdk.Apps.Configuration.Commands;

/// <summary>
/// Deletes the domain related details, where a domain is a topic for which configuration is being
/// done.
/// </summary>
public sealed class DeleteConfigurationAppDomain : ConfigurationCommandBase<DeleteConfigurationAppDomain, DeleteConfigurationAppDomainRequest, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public DeleteConfigurationAppDomain(object? parameters = null) : base(parameters)
    {
    }
}

/// <summary>
/// Input for the Configuration App command DeleteConfigurationAppDomain.
/// </summary>
public sealed class DeleteConfigurationAppDomainRequest
{
    /// <summary>
    /// Creates the DeleteConfigurationAppDomainRequest payload with its required fields.
    /// </summary>
    /// <param name="configurationAppDomainId">
    /// The Opcenter ConfigurationAppDomainId value.
    /// </param>
    public DeleteConfigurationAppDomainRequest(Guid configurationAppDomainId)
    {
        ConfigurationAppDomainId = configurationAppDomainId;
    }

    /// <summary>
    /// The identifier of the domain.
    /// </summary>
    public Guid ConfigurationAppDomainId { get; init; }
}
