namespace Opcenter.Sdk.OperationalData.Entitys.Types.MaterialIssuing.Contracts;

/// <summary>
/// No description provided
/// </summary>
public class MTUAInfo
{
    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? Code { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? CodeType { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public Guid Id { get; set; }
}
