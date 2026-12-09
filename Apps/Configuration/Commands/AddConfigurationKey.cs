using Opcenter.Sdk.Apps.Configuration.Commands.Base;

namespace Opcenter.Sdk.Apps.Configuration.Commands;

/// <summary>
/// Adds the configuration key.
/// </summary>
public sealed class AddConfigurationKey : ConfigurationCommandBase<AddConfigurationKey, AddConfigurationKeyRequest, AddConfigurationKeyResponse>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public AddConfigurationKey(object? parameters = null) : base(parameters)
    {
    }
}

/// <summary>
/// Input for the Configuration App command AddConfigurationKey.
/// </summary>
public sealed class AddConfigurationKeyRequest
{
    /// <summary>
    /// Creates the AddConfigurationKeyRequest payload with its required fields.
    /// </summary>
    /// <param name="nId">
    /// The Opcenter NId value.
    /// </param>
    /// <param name="type">
    /// The Opcenter Type value.
    /// </param>
    /// <param name="category">
    /// The Opcenter Category value.
    /// </param>
    /// <param name="isProtected">
    /// The Opcenter IsProtected value.
    /// </param>
    /// <param name="isMultivalue">
    /// The Opcenter IsMultivalue value.
    /// </param>
    /// <param name="configurationAppDomain_Id">
    /// The Opcenter ConfigurationAppDomain_Id value.
    /// </param>
    public AddConfigurationKeyRequest(
        string nId,
        string @type,
        string category,
        bool isProtected,
        bool isMultivalue,
        Guid configurationAppDomain_Id)
    {
        ArgumentNullException.ThrowIfNull(nId);
        NId = nId;
        ArgumentNullException.ThrowIfNull(@type);
        Type = @type;
        ArgumentNullException.ThrowIfNull(category);
        Category = category;
        IsProtected = isProtected;
        IsMultivalue = isMultivalue;
        ConfigurationAppDomain_Id = configurationAppDomain_Id;
    }

    /// <summary>
    /// The natural identifier of configuration key. Maximum length is 255.
    /// </summary>
    public string NId { get; init; }

    /// <summary>
    /// The name of configuration key. Maximum length is 255.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// The data type of configuration key. Maximum length is 255.
    /// </summary>
    public string Type { get; init; }

    /// <summary>
    /// The value of configuration key. Maximum length is 4000.
    /// </summary>
    public string? Val { get; init; }

    /// <summary>
    /// The category of the configuration key, such Engineering or Runtime. Maximum length is 255.
    /// </summary>
    public string Category { get; init; }

    /// <summary>
    /// Indicates if the configuration key is protected. If set to True, it cannot be used by external
    /// user, but can be used internally for some configuration.
    /// </summary>
    public bool IsProtected { get; init; }

    /// <summary>
    /// Indicates if the configuration key contains multiple values.
    /// </summary>
    public bool IsMultivalue { get; init; }

    /// <summary>
    /// The identifier of the domain, where a domain is a topic for which configuration is being done.
    /// </summary>
    public Guid ConfigurationAppDomain_Id { get; init; }

    /// <summary>
    /// Additional information of the Configuration Key. Maximum length is 255.
    /// </summary>
    public string? Description { get; init; }
}

/// <summary>
/// Output of the Configuration App command AddConfigurationKey.
/// </summary>
public sealed class AddConfigurationKeyResponse : CommandResponse
{
    /// <summary>
    /// The identifier of the configuration key.
    /// </summary>
    public Guid? ConfigurationKeyId { get; init; }
}
