namespace Opcenter.Sdk.Apps.Reference.Commands.Parameters;

/// <summary>
/// Represents a base UoM in terms of natural key identifier, name and description.
/// </summary>
public sealed class BaseUoMParameterType
{
    /// <summary>
    /// Creates the BaseUoMParameterType payload with its required fields.
    /// </summary>
    /// <param name="nId">
    /// The Opcenter NId value.
    /// </param>
    public BaseUoMParameterType(string nId)
    {
        ArgumentNullException.ThrowIfNull(nId);
        NId = nId;
    }

    /// <summary>
    /// The natural key identifier of the base UoM. Maximum length is 255.
    /// </summary>
    public string NId { get; init; }

    /// <summary>
    /// The name assigned to the base UoM. Maximum length is 255.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// Additional information on the base UoM. Maximum length is 512.
    /// </summary>
    public string? Description { get; init; }
}
