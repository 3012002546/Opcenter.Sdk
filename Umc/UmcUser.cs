namespace Opcenter.Sdk.Umc;

/// <summary>
/// A user in the UMC directory.
/// </summary>
public sealed class UmcUser
{
    /// <summary>
    /// The numeric UMC user ID.
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// The UMC user name.
    /// </summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// The user's full name, when provided.
    /// </summary>
    public string? FullName { get; init; }

    /// <summary>
    /// The user's given name, when provided in the details.
    /// </summary>
    public string? FirstName { get; init; }

    /// <summary>
    /// The user's family name, when provided in the details.
    /// </summary>
    public string? LastName { get; init; }

    /// <summary>
    /// The user's UMC groups, when provided in the details.
    /// </summary>
    public IReadOnlyList<UmcGroup>? Groups { get; init; }
}
