using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Umc;

/// <summary>
/// A group in the UMC directory.
/// </summary>
public sealed class UmcGroup
{
    /// <summary>
    /// The numeric UMC group ID.
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// The UMC group name.
    /// </summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// The group description, when provided.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// The users returned with the group details, when provided.
    /// </summary>
    [JsonPropertyName("users")]
    public IReadOnlyList<UmcUser>? Members { get; init; }
}
