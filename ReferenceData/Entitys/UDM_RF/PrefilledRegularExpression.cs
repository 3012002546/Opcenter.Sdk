namespace Opcenter.Sdk.ReferenceData.Entitys.UDM_RF;

/// <summary>
/// Define a Regular Expression.
/// </summary>
[OpcenterApp(OpcenterApps.Reference)]
public class PrefilledRegularExpression : Entity<PrefilledRegularExpression>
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
