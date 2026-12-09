namespace Opcenter.Sdk.Apps.Reference.Commands.Parameters;

/// <summary>
/// Defines the information needed to create a Status: identifier of the related Status Definition,
/// name and description.
/// </summary>
public sealed class StatusParameterType
{
    /// <summary>
    /// Creates the StatusParameterType payload with its required fields.
    /// </summary>
    /// <param name="statusDefinitionId">
    /// The Opcenter StatusDefinitionId value.
    /// </param>
    public StatusParameterType(Guid statusDefinitionId)
    {
        StatusDefinitionId = statusDefinitionId;
    }

    /// <summary>
    /// The primary key identifier of the related Status Definition used to define the Status.
    /// </summary>
    public Guid StatusDefinitionId { get; init; }

    /// <summary>
    /// The name assigned to the Status. Maximum length is 255.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// Additional information on the Status. Maximum length is 512.
    /// </summary>
    public string? Description { get; init; }
}
