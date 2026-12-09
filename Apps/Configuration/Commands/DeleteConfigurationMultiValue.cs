using Opcenter.Sdk.Apps.Configuration.Commands.Base;

namespace Opcenter.Sdk.Apps.Configuration.Commands;

/// <summary>
/// Deletes the selected value from the multiple values using its identifier.
/// </summary>
public sealed class DeleteConfigurationMultiValue : ConfigurationCommandBase<DeleteConfigurationMultiValue, DeleteConfigurationMultiValueRequest, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public DeleteConfigurationMultiValue(object? parameters = null) : base(parameters)
    {
    }
}

/// <summary>
/// Input for the Configuration App command DeleteConfigurationMultiValue.
/// </summary>
public sealed class DeleteConfigurationMultiValueRequest
{
    /// <summary>
    /// Creates the DeleteConfigurationMultiValueRequest payload with its required fields.
    /// </summary>
    /// <param name="configurationKey_Id">
    /// The Opcenter ConfigurationKey_Id value.
    /// </param>
    /// <param name="nId">
    /// The Opcenter NId value.
    /// </param>
    public DeleteConfigurationMultiValueRequest(Guid configurationKey_Id, string nId)
    {
        ConfigurationKey_Id = configurationKey_Id;
        ArgumentNullException.ThrowIfNull(nId);
        NId = nId;
    }

    /// <summary>
    /// The identifier of the selected value to be deleted.
    /// </summary>
    public Guid ConfigurationKey_Id { get; init; }

    /// <summary>
    /// The identifier of the selected value to be deleted. Maximum length is 255.
    /// </summary>
    public string NId { get; init; }
}
