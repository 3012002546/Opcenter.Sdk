using Opcenter.Sdk.Apps.Configuration.Commands.Base;
using Opcenter.Sdk.Apps.Configuration.Commands.Parameters;

namespace Opcenter.Sdk.Apps.Configuration.Commands;

/// <summary>
/// Lets you edit multiple values at a time, of a configuration key from the Service Layer.
/// </summary>
public sealed class SetConfigurationKeyMultiValues : ConfigurationCommandBase<SetConfigurationKeyMultiValues, SetConfigurationKeyMultiValuesRequest, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public SetConfigurationKeyMultiValues(object? parameters = null) : base(parameters)
    {
    }
}

/// <summary>
/// Input for the Configuration App command SetConfigurationKeyMultiValues.
/// </summary>
public sealed class SetConfigurationKeyMultiValuesRequest
{
    /// <summary>
    /// Creates the SetConfigurationKeyMultiValuesRequest payload with its required fields.
    /// </summary>
    /// <param name="keyId">
    /// The Opcenter KeyId value.
    /// </param>
    /// <param name="valueList">
    /// The Opcenter ValueList value.
    /// </param>
    public SetConfigurationKeyMultiValuesRequest(string keyId, List<KeyMultiValueParameterType> valueList)
    {
        ArgumentNullException.ThrowIfNull(keyId);
        KeyId = keyId;
        ArgumentNullException.ThrowIfNull(valueList);
        ValueList = valueList;
    }

    /// <summary>
    /// The identifier of the key of the configuration key. Maximum length is 255.
    /// </summary>
    public string KeyId { get; init; }

    /// <summary>
    /// The list of values of the configuration key.
    /// </summary>
    public List<KeyMultiValueParameterType> ValueList { get; init; }
}
