namespace Opcenter.Sdk.Umc;

/// <summary>
/// Identifies the user signed in to the current UMC session.
/// </summary>
public sealed class UmcIdentity
{
    /// <summary>
    /// The signed-in user name.
    /// </summary>
    public string UserName { get; init; } = string.Empty;

    /// <summary>
    /// The signed-in user's full name, when provided.
    /// </summary>
    public string? FullName { get; init; }
}
