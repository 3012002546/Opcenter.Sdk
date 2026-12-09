using Opcenter.Sdk.Apps.Configuration.Commands.Base;

namespace Opcenter.Sdk.Apps.Configuration.Commands;

/// <summary>
/// Lets you edit multiple values of configuration key.
/// </summary>
public sealed class SetConfigurationKeyMultiValue : ConfigurationCommandBase<SetConfigurationKeyMultiValue, SetConfigurationKeyMultiValueRequest, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public SetConfigurationKeyMultiValue(object? parameters = null) : base(parameters)
    {
    }
}

/// <summary>
/// Input for the Configuration App command SetConfigurationKeyMultiValue.
/// </summary>
public sealed class SetConfigurationKeyMultiValueRequest
{
    /// <summary>
    /// Creates the SetConfigurationKeyMultiValueRequest payload with its required fields.
    /// </summary>
    /// <param name="nId">
    /// The Opcenter NId value.
    /// </param>
    /// <param name="val">
    /// The Opcenter Val value.
    /// </param>
    /// <param name="configurationKey_Id">
    /// The Opcenter ConfigurationKey_Id value.
    /// </param>
    public SetConfigurationKeyMultiValueRequest(string nId, string val, Guid configurationKey_Id)
    {
        ArgumentNullException.ThrowIfNull(nId);
        NId = nId;
        ArgumentNullException.ThrowIfNull(val);
        Val = val;
        ConfigurationKey_Id = configurationKey_Id;
    }

    /// <summary>
    /// The natural identifier of the key of the configuration key. Maximum length is 255.
    /// </summary>
    public string NId { get; init; }

    /// <summary>
    /// The list of values of the configuration key. Maximum length is 4000.
    /// </summary>
    public string Val { get; init; }

    /// <summary>
    /// The identifier of the key of the configuration key.
    /// </summary>
    public Guid ConfigurationKey_Id { get; init; }
}
