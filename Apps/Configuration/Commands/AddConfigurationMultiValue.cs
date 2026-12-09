using Opcenter.Sdk.Apps.Configuration.Commands.Base;

namespace Opcenter.Sdk.Apps.Configuration.Commands;

/// <summary>
/// Adds multiple values to a Configuration Key.
/// </summary>
public sealed class AddConfigurationMultiValue : ConfigurationCommandBase<AddConfigurationMultiValue, AddConfigurationMultiValueRequest, AddConfigurationMultiValueResponse>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public AddConfigurationMultiValue(object? parameters = null) : base(parameters)
    {
    }
}

/// <summary>
/// Input for the Configuration App command AddConfigurationMultiValue.
/// </summary>
public sealed class AddConfigurationMultiValueRequest
{
    /// <summary>
    /// Creates the AddConfigurationMultiValueRequest payload with its required fields.
    /// </summary>
    /// <param name="nId">
    /// The Opcenter NId value.
    /// </param>
    /// <param name="val">
    /// The Opcenter Val value.
    /// </param>
    /// <param name="configurationKey">
    /// The Opcenter ConfigurationKey value.
    /// </param>
    /// <param name="type">
    /// The Opcenter Type value.
    /// </param>
    public AddConfigurationMultiValueRequest(string nId, string val, Guid configurationKey, string @type)
    {
        ArgumentNullException.ThrowIfNull(nId);
        NId = nId;
        ArgumentNullException.ThrowIfNull(val);
        Val = val;
        ConfigurationKey = configurationKey;
        ArgumentNullException.ThrowIfNull(@type);
        Type = @type;
    }

    /// <summary>
    /// The natural identifier of the value. Maximum length is 255.
    /// </summary>
    public string NId { get; init; }

    /// <summary>
    /// The name of the value. Maximum length is 255.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// The actual value. Maximum length is 4000.
    /// </summary>
    public string Val { get; init; }

    /// <summary>
    /// The identifier of the Configuration Key to which multiple values are to be added.
    /// </summary>
    public Guid ConfigurationKey { get; init; }

    /// <summary>
    /// The data type of the value. Maximum length is 255.
    /// </summary>
    public string Type { get; init; }

    /// <summary>
    /// Additional information about the value. Maximum length is 255.
    /// </summary>
    public string? Description { get; init; }
}

/// <summary>
/// Output of the Configuration App command AddConfigurationMultiValue.
/// </summary>
public sealed class AddConfigurationMultiValueResponse : CommandResponse
{
    /// <summary>
    /// The identifier of the multiple value configuration.
    /// </summary>
    public Guid? ConfigurationMultiValueId { get; init; }
}
