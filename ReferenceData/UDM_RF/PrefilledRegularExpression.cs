namespace Opcenter.Sdk.ReferenceData.UDM_RF;

/// <summary>
/// Define a Regular Expression.
/// </summary>
public class PrefilledRegularExpression : Entity
{
    /// <summary>
    /// -
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// </remarks>
    public string? NId { get; set; }

    /// <summary>
    /// -
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// </remarks>
    public string? TextualExpression { get; set; }
}
