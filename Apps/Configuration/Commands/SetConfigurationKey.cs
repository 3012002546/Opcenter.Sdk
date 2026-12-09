using Opcenter.Sdk.Apps.Configuration.Commands.Base;

namespace Opcenter.Sdk.Apps.Configuration.Commands;

/// <summary>
/// Lets you edit the value of configuration key.
/// </summary>
public sealed class SetConfigurationKey : ConfigurationCommandBase<SetConfigurationKey, SetConfigurationKeyRequest, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public SetConfigurationKey(object? parameters = null) : base(parameters)
    {
    }
}

/// <summary>
/// Input for the Configuration App command SetConfigurationKey.
/// </summary>
public sealed class SetConfigurationKeyRequest
{
    /// <summary>
    /// Creates the SetConfigurationKeyRequest payload with its required fields.
    /// </summary>
    /// <param name="nId">
    /// The Opcenter NId value.
    /// </param>
    /// <param name="appDomainId">
    /// The Opcenter AppDomainId value.
    /// </param>
    public SetConfigurationKeyRequest(string nId, Guid appDomainId)
    {
        ArgumentNullException.ThrowIfNull(nId);
        NId = nId;
        AppDomainId = appDomainId;
    }

    /// <summary>
    /// The value of configuration key. Maximum length is 4000.
    /// </summary>
    public string? Val { get; init; }

    /// <summary>
    /// The natural identifier of configuration key. Maximum length is 255.
    /// </summary>
    public string NId { get; init; }

    /// <summary>
    /// The identifier of configuration key.
    /// </summary>
    public Guid AppDomainId { get; init; }
}
