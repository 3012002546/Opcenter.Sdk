namespace Opcenter.Sdk.Apps.Configuration.Commands.Parameters;

/// <summary>
/// Defines the (key, value) of parameters used in a command.
/// </summary>
public sealed class KeyMultiValueParameterType
{
    /// <summary>
    /// Creates the KeyMultiValueParameterType payload with its required fields.
    /// </summary>
    /// <param name="key">
    /// The Opcenter Key value.
    /// </param>
    /// <param name="val">
    /// The Opcenter Val value.
    /// </param>
    public KeyMultiValueParameterType(string key, string val)
    {
        ArgumentNullException.ThrowIfNull(key);
        Key = key;
        ArgumentNullException.ThrowIfNull(val);
        Val = val;
    }

    /// <summary>
    /// The key of configuration key. For example, Name. Maximum length is 255.
    /// </summary>
    public string Key { get; init; }

    /// <summary>
    /// The value of the configuration key. Maximum length is 4000.
    /// </summary>
    public string Val { get; init; }
}
