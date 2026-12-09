using Opcenter.Sdk.Apps.Configuration.Commands.Base;

namespace Opcenter.Sdk.Apps.Configuration.Commands;

/// <summary>
/// Deletes the configuration key.
/// </summary>
public sealed class DeleteConfigurationKey : ConfigurationCommandBase<DeleteConfigurationKey, DeleteConfigurationKeyRequest, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public DeleteConfigurationKey(object? parameters = null) : base(parameters)
    {
    }
}

/// <summary>
/// Input for the Configuration App command DeleteConfigurationKey.
/// </summary>
public sealed class DeleteConfigurationKeyRequest
{
    /// <summary>
    /// Creates the DeleteConfigurationKeyRequest payload with its required fields.
    /// </summary>
    /// <param name="appDomainId">
    /// The Opcenter AppDomainId value.
    /// </param>
    /// <param name="nId">
    /// The Opcenter NId value.
    /// </param>
    public DeleteConfigurationKeyRequest(Guid appDomainId, string nId)
    {
        AppDomainId = appDomainId;
        ArgumentNullException.ThrowIfNull(nId);
        NId = nId;
    }

    /// <summary>
    /// The identifier of the domain.
    /// </summary>
    public Guid AppDomainId { get; init; }

    /// <summary>
    /// The natural identifier of the configuration key. Maximum length is 255.
    /// </summary>
    public string NId { get; init; }
}
